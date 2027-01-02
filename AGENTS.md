# Mimi 项目协作提示

## 用户要求上传 GitHub 时

收到“上传 GitHub”“推送源码”“除了模型以外上传”等明确指令后，直接按下面的流程处理。普通开发任务不自动上传。用户当次指定的仓库、分支或范围优先。

默认目标为 `https://github.com/StarComeCanGrip/Mimi.git` 的 `main`。使用 **GitHub CLI 认证 + HTTPS**。这台机器曾因直连超时导致 CLI 自动续期失败，随后返回 401。沿用当前 Windows 用户的系统代理后已成功推送。先走这条路径，不要因一次 401 就切 SSH 或要求重新登录。

### 核对提交范围

1. 查看 `git status -sb`、`git diff --cached`、当前分支、上游和 `git remote get-url --push origin`。核对已有暂存内容及本地未推送的提交。保留用户的工作，不重置、不清理目录。
2. 默认发布源码、模拟规则、训练脚本、配招表、测试和文档。按路径暂存，避免根目录一键全加。排除模型权重（含内置和候选的 `.net`、`.pt`、`.pth`、`.onnx`、`.safetensors`、`.ckpt`、`.weights`）、训练产物、编译输出、运行库、游戏素材、压缩包、私人战报、账号配置和密钥。保留 `TrainingMoves.json`、词表和 `Protocol/Models` 下的 C# 源码。
3. 检查 `docs/许可与来源说明.md` 和 `docs/使用说明.txt`。本地曾有较旧的许可文字，避免无意覆盖仓库的开源声明。功能更新可按差异块单独暂存。
4. 用 `git diff --cached --name-status` 和 `git diff --cached --numstat` 复核文件、二进制和敏感信息。写中文提交说明。若缺少 Git 身份，确认账号后沿用该仓库此前同账号的 GitHub 隐私邮箱，仅用本次 `git -c` 设置。已有合适提交时直接推送。

### 使用 Windows PowerShell 推送

在仓库根目录执行。每次新开命令进程都要重新设置代理。沙箱的用户配置可能和桌面用户不同，若沙箱限制网络或 Git 写入，按当前环境的审批规则在实际 Windows 用户上下文执行。不要输出代理地址、令牌或私钥，不改全局配置。

```powershell
$ErrorActionPreference = 'Stop'
$uri = [Uri]'https://github.com/'
$proxy = [System.Net.WebRequest]::GetSystemWebProxy().GetProxy($uri)
if ($proxy -ne $uri -and $proxy.Scheme -in @('http','https')) {
    $env:HTTPS_PROXY = $proxy.AbsoluteUri
}
$env:GH_PROMPT_DISABLED = '1'
$env:GIT_TERMINAL_PROMPT = '0'
$repo = 'StarComeCanGrip/Mimi'
$branch = 'main'
if ((git remote get-url --push origin) -ne "https://github.com/$repo.git") { throw '请核对 origin' }
if ((git branch --show-current) -ne $branch) { throw '请核对当前分支' }
$commit = git rev-parse --verify HEAD
if ($LASTEXITCODE -ne 0) { throw '找不到本地提交' }
$canPush = gh api "repos/$repo" --jq '.permissions.push'
if ($LASTEXITCODE -ne 0 -or $canPush -ne 'true') { throw '请检查 CLI 登录和仓库写权限' }
git -c credential.helper= -c 'credential.helper=!gh auth git-credential' -c http.version=HTTP/1.1 -c http.postBuffer=16777216 push --porcelain origin "${commit}:refs/heads/$branch"
$pushExit = $LASTEXITCODE
$remote = gh api "repos/$repo/git/ref/heads/$branch" --jq '.object.sha'
if ($LASTEXITCODE -ne 0 -or $remote -ne $commit) { throw "远端尚未核实，push 退出码 $pushExit" }
Write-Output "已核实 https://github.com/$repo/commit/$commit"
```

如遇超时或连接重置，先通过 CLI 查远端提交号，确认尚未推送再有限重试。远端有新提交时先检查分叉，不强推。只有在系统代理下仍确认登录失效时，才请用户完成 GitHub 官方授权。无需用户在聊天里提供密钥。

最后简要报告分支、提交链接、模型是否排除，以及仍留在本地的重要变更。未经远端核验，不宣称上传成功。
