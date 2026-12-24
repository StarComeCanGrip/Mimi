"""Export the prepared native battle plan without real-time playback."""
import time

PROCESS_STARTED = time.perf_counter()
import argparse
import ctypes
from functools import partial
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
import json
from pathlib import Path
import subprocess
import socket
import struct
import sys
import threading
import concurrent.futures
import urllib.error
import urllib.request
import shutil

ROOT = Path(__file__).resolve().parent
sys.path.insert(0, str(ROOT / 'python-lib'))
from playwright.sync_api import sync_playwright


class AssetHandler(SimpleHTTPRequestHandler):
    protocol_version = 'HTTP/1.1'
    def setup(self):
        super().setup()
        self.connection.setsockopt(socket.IPPROTO_TCP, socket.TCP_NODELAY, 1)

    def log_message(self, *_):
        pass

    def translate_path(self, path):
        relative = super().translate_path(path)
        name = Path(relative).name
        if name == 'native-plan-v2.json':
            return str(self.server.plan_path)
        if name in self.server.asset_files:
            return str(self.server.asset_files[name])
        return relative


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('output', type=Path)
    parser.add_argument('--profile', action='store_true')
    parser.add_argument('--plan', required=True, type=Path)
    parser.add_argument('--cache', required=True, type=Path)
    args = parser.parse_args()
    output = args.output.resolve()
    if output.exists():
        raise FileExistsError(output)
    partial_video = output.with_suffix('.partial.mp4')
    encoder = None
    started = PROCESS_STARTED
    args.cache.mkdir(parents=True, exist_ok=True)
    plan = json.loads(args.plan.read_text(encoding='utf-8-sig'))
    asset_files = {}
    def prepare_asset(asset):
        if not asset.get('url'):
            return
        path = args.cache / asset['file']
        seed = ROOT / 'seed-assets' / asset['file']
        if not path.exists():
            if seed.exists():
                shutil.copyfile(seed, path)
            else:
                print('STATUS 下载素材 ' + asset['key'], flush=True)
                try:
                    with urllib.request.urlopen(asset['url'], timeout=30) as response:
                        data = response.read()
                except urllib.error.HTTPError as error:
                    # The official client also loads weather/<id>.swf and simply shows no icon when it is absent.
                    if error.code == 404 and asset['key'].startswith('weather'):
                        print('STATUS 官方缺少天气素材 ' + asset['key'], flush=True)
                        return
                    raise RuntimeError(f"素材下载失败 {asset['key']} HTTP {error.code}: {asset['url']}") from error
                if path.suffix == '.swf' and data[:3] not in (b'CWS', b'FWS', b'ZWS'):
                    raise ValueError('素材下载无效：' + asset['key'])
                temporary = path.with_suffix(path.suffix + '.partial')
                temporary.write_bytes(data)
                temporary.replace(path)
        asset_files[asset['file']] = path
    with concurrent.futures.ThreadPoolExecutor(max_workers=4) as pool:
        list(pool.map(prepare_asset, plan['assets']))
    available = [asset for asset in plan['assets'] if not asset.get('url') or asset['file'] in asset_files]
    if len(available) != len(plan['assets']):
        plan['assets'] = available
        args.plan.write_text(json.dumps(plan, ensure_ascii=False), encoding='utf-8')
    # Child browser processes inherit this mask. Avoid efficiency cores for the serial Flash VM.
    kernel = ctypes.WinDLL('kernel32', use_last_error=True)
    length = ctypes.c_ulong()
    kernel.GetSystemCpuSetInformation(None, 0, ctypes.byref(length), None, 0)
    cpu_data = ctypes.create_string_buffer(length.value)
    if not kernel.GetSystemCpuSetInformation(cpu_data, length, ctypes.byref(length), None, 0):
        raise ctypes.WinError(ctypes.get_last_error())
    classes = {}
    offset = 0
    while offset < length.value:
        size, kind = struct.unpack_from('II', cpu_data, offset)
        if kind == 0 and struct.unpack_from('H', cpu_data, offset + 12)[0] == 0:
            classes[cpu_data.raw[offset + 14]] = cpu_data.raw[offset + 18]
        offset += size
    if len(set(classes.values())) > 1:
        mask = sum(1 << cpu for cpu, efficiency in classes.items() if efficiency == max(classes.values()))
        if not kernel.SetProcessAffinityMask(ctypes.c_void_p(-1), ctypes.c_size_t(mask)):
            raise ctypes.WinError(ctypes.get_last_error())
    server = ThreadingHTTPServer(('127.0.0.1', 0), partial(AssetHandler, directory=str(ROOT)))
    server.plan_path = args.plan
    server.asset_files = asset_files
    with socket.socket() as reservation:
        reservation.bind(('127.0.0.1', 0))
        mux_port = reservation.getsockname()[1]
    thread = threading.Thread(target=server.serve_forever, daemon=True)
    thread.start()
    try:
        encoder = subprocess.Popen([str(ROOT / 'ReplayVideoWorker.exe'), str(partial_video), str(mux_port),
            str(ROOT / 'ffmpeg.exe')], stdout=subprocess.PIPE, text=True, creationflags=subprocess.CREATE_NO_WINDOW)
        with sync_playwright() as p:
            driver_ready = time.perf_counter()
            browser = p.chromium.launch_persistent_context(str(args.cache / 'browser-profile'),
                channel='msedge', headless=True, viewport={'width':960, 'height':560}, args=[
                '--js-flags=--wasm-tiering-budget=1000', '--disable-background-timer-throttling', '--disable-gpu-vsync', '--disable-frame-rate-limit'])
            try:
                page = browser.pages[0]
                browser_ready = time.perf_counter()
                page.on('pageerror', lambda error: print(f'Browser error: {error}', flush=True))
                page.set_default_timeout(30000)
                page.expose_function('exportProgress', lambda percent: print(f'PROGRESS {percent}', flush=True))
                page.goto(f'http://127.0.0.1:{server.server_port}/fast-export.html?muxPort={mux_port}')
                session = browser.browser.new_browser_cdp_session()
                # Only this isolated export browser; priority disappears when its processes exit.
                kernel.OpenProcess.restype = ctypes.c_void_p
                for process in session.send('SystemInfo.getProcessInfo')['processInfo']:
                    if process['type'] not in ['renderer', 'GPU']:
                        continue
                    handle = kernel.OpenProcess(0x0200, False, process['id'])
                    if not handle:
                        raise ctypes.WinError(ctypes.get_last_error())
                    try:
                        if not kernel.SetPriorityClass(ctypes.c_void_p(handle), 0x8000):
                            raise ctypes.WinError(ctypes.get_last_error())
                    finally:
                        kernel.CloseHandle(ctypes.c_void_p(handle))
                session.detach()
                deadline = time.perf_counter() + 30
                while True:
                    status = page.evaluate('window.player?.ruffle().callExternalInterface("probeStatus")')
                    if status == 'ready':
                        break
                    if status and status.startswith('Error'):
                        raise RuntimeError(status)
                    if time.perf_counter() > deadline:
                        raise TimeoutError(f'Native assets did not initialize: {status}')
                    page.wait_for_timeout(25)
                ready = time.perf_counter()
                if encoder.stdout.readline().strip() != 'Encoder ready':
                    raise RuntimeError('MP4 receiver could not start')
                print('STATUS 正在生成视频', flush=True)
                if args.profile:
                    profiler = browser.new_cdp_session(page)
                    profiler.send('Profiler.enable')
                    profiler.send('Profiler.start')
                result = page.evaluate('exportVideo()')
                result['startupSeconds'] = ready - started
                result['startupStages'] = {'driver': driver_ready - started, 'browser': browser_ready - driver_ready, 'assets': ready - browser_ready}
                if args.profile:
                    output.with_suffix('.cpuprofile').write_text(json.dumps(profiler.send('Profiler.stop')['profile']), encoding='utf8')
                encoder.communicate(timeout=10)
                if encoder.returncode:
                    raise RuntimeError(f'MP4 receiver exited with {encoder.returncode}')
                report = result.pop('report')
                if report['status'] != f"complete {report['total']}/{report['total']}":
                    raise RuntimeError('Battle did not finish')
                partial_video.rename(output)
                result['totalSeconds'] = time.perf_counter() - started
                partial_video.with_suffix('.json').rename(output.with_suffix('.json'))
                output.with_suffix('.timing.json').write_text(json.dumps(result, indent=2), encoding='utf8')
                print(json.dumps(result, indent=2), flush=True)
            finally:
                browser.close()
    finally:
        if encoder and encoder.poll() is None:
            encoder.terminate()
            encoder.wait(timeout=10)
        server.shutdown()
        server.server_close()


if __name__ == '__main__':
    main()
