using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Security.Deobfuscation;

using Mimi.Security.Crypto;
using Mimi.Security.Diagnostics;

namespace Mimi.Security.Licensing;

public sealed class LicenseGate
{
	private readonly SecurityOptions S3JGaDDAJH;

	private readonly SecurityLog SkpG99n3Df;

	public ISecretProtector Protector { get; }

	public string DeviceTag { get; }

	public LicenseCacheStore Cache { get; }

	public ClockGuard Clock { get; }

	public RevocationStore Revocations { get; }

	public LicenseGate(SecurityOptions options, ISecretProtector? protector = null, string? deviceTag = null, SecurityLog? log = null)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		if (options != null)
		{
			S3JGaDDAJH = options;
			SkpG99n3Df = log ?? options.CreateLog(2097152L);
			this.Protector = protector ?? SecretProtector.Default;
			this.DeviceTag = deviceTag ?? DeviceFingerprint.Current();
			this.Cache = new LicenseCacheStore(Protector, options.LicenseCachePath, DeviceTag, SkpG99n3Df);
			this.Revocations = new RevocationStore(options.RevocationsPath);
			this.Clock = new ClockGuard(Protector, options.ClockStatePath, DeviceTag, options.ClockTolerance, options.ForwardJumpThreshold, SkpG99n3Df);
			return;
		}
		throw new ArgumentNullException("options");
	}

	public LicenseDecision Evaluate(DateTimeOffset? now = null)
	{
		DateTimeOffset now2 = now ?? DateTimeOffset.Now;
		ClockObservation clockObservation = Clock.Observe(now2);
		LicenseCacheLoad licenseCacheLoad = Cache.Load();
		if (clockObservation.Verdict == ClockVerdict.Fresh && licenseCacheLoad.IsOk && licenseCacheLoad.Record.TrustedTime > 0)
		{
			ClockObservation clockObservation2 = new ClockObservation(ClockVerdict.StateReset, clockObservation.State, "授权缓存存在但时钟状态缺失（疑似被重置）", clockObservation.EffectiveNowUnix, clockObservation.SkewSeconds);
			clockObservation = clockObservation2;
		}
		LicenseDecision licenseDecision = OfflinePolicy.Evaluate(licenseCacheLoad, DeviceTag, now2.ToUnixTimeSeconds(), clockObservation, S3JGaDDAJH.LicensePublicKeyB64, S3JGaDDAJH.Issuer);
		if (licenseDecision.AllowLaunch && licenseCacheLoad.IsOk)
		{
			RevocationLoad revocationLoad = Revocations.Load(S3JGaDDAJH.LicensePublicKeyB64, now2.ToUnixTimeSeconds());
			if (revocationLoad.IsUsable && revocationLoad.List.IsRevoked(licenseCacheLoad.Record.LicenseId, licenseCacheLoad.Record.Epoch))
			{
				RevocationEntry revocationEntry = revocationLoad.List.Find(licenseCacheLoad.Record.LicenseId);
				SkpG99n3Df.Warn("license", "REVOCATION_LIST_HIT", licenseCacheLoad.Record.LicenseId + " " + revocationEntry?.Reason);
				licenseDecision = new LicenseDecision(LicenseStatus.Revoked, "REVOKED_BY_LIST", AllowLaunch: false, AllowOnlineRecovery: false, RequiresRevalidation: true, 0, licenseDecision.EffectiveNowUnix, licenseDecision.Notes.Concat(new string[1] { "吊销列表命中：" + (revocationEntry?.Reason ?? "revoked") }).ToList());
			}
			else if (revocationLoad.Status == RevocationStatus.Invalid)
			{
				SkpG99n3Df.Warn("license", "REVOCATION_LIST_INVALID", revocationLoad.Detail);
			}
		}
		if (licenseDecision.AllowLaunch)
		{
			if (licenseDecision.Status == LicenseStatus.GraceDegraded)
			{
				SkpG99n3Df.Info("license", "OFFLINE_GRACE", licenseDecision.Describe());
			}
		}
		else
		{
			SkpG99n3Df.Warn("license", (licenseDecision.Reason.Length == 0) ? licenseDecision.Status.ToString() : licenseDecision.Reason, licenseDecision.Describe() + " | " + string.Join(" | ", licenseDecision.Notes));
		}
		return licenseDecision;
	}

	public bool AcceptServerGrant(string token, string keyHint, string plan, string licenseId, long licenseExpiresAt, long tokenExpiresAt, long graceUntil, int epoch, long serverTimeUnix, out string error)
	{
		TokenVerdict tokenVerdict = TokenVerifier.Verify(token, S3JGaDDAJH.LicensePublicKeyB64 ?? "", new TokenVerifyOptions(S3JGaDDAJH.Issuer, null, DeviceTag));
		if (tokenVerdict.Status != TokenStatus.Ok && tokenVerdict.Status != TokenStatus.Expired)
		{
			error = "服务端 token 不可用: " + tokenVerdict.Status.ToString() + " " + tokenVerdict.Detail;
			SkpG99n3Df.Warn("license", "GRANT_TOKEN_INVALID", error);
			return false;
		}
		Clock.AcceptServerTime(serverTimeUnix, DateTimeOffset.Now);
		LicenseCacheRecord record = new LicenseCacheRecord
		{
			Token = token,
			KeyHint = (keyHint ?? ""),
			Device = DeviceTag,
			Plan = (plan ?? ""),
			LicenseId = (licenseId ?? ""),
			LicenseExpiresAt = licenseExpiresAt,
			TokenExpiresAt = tokenExpiresAt,
			GraceUntil = graceUntil,
			LastVerifiedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
			TrustedTime = serverTimeUnix,
			Epoch = epoch,
			Mono = (Clock.Peek()?.Mono ?? 0),
			Revoked = false,
			LastReason = ""
		};
		if (!Cache.Save(record, out error))
		{
			return false;
		}
		SkpG99n3Df.Info("license", "GRANT_SAVED", "licenseId=" + licenseId + " plan=" + plan);
		return true;
	}

	public bool UpdateRevocations(string signedJson, out string error)
	{
		if (!RevocationList.TryVerify(signedJson, S3JGaDDAJH.LicensePublicKeyB64 ?? "", out VerifiedRevocationList list, out error))
		{
			return false;
		}
		if (!Revocations.Save(signedJson, DateTimeOffset.UtcNow, out error))
		{
			return false;
		}
		SkpG99n3Df.Info("license", "REVOCATION_LIST_UPDATED", "entries=" + list.Entries.Count + " nextUpdate=" + list.NextUpdate);
		return true;
	}

	public void MarkRevoked(string reason)
	{
		LicenseCacheLoad licenseCacheLoad = Cache.Load();
		if (licenseCacheLoad.IsOk)
		{
			LicenseCacheRecord record = licenseCacheLoad.Record;
			record.Revoked = true;
			record.LastReason = reason ?? "REVOKED";
			record.GraceUntil = 0L;
			Cache.Save(record, out string _);
			SkpG99n3Df.Warn("license", "GRANT_REVOKED", record.LastReason);
		}
	}

	public string Describe()
	{
		LicenseCacheLoad licenseCacheLoad = Cache.Load();
		if (!licenseCacheLoad.IsOk)
		{
			return "cache=" + licenseCacheLoad.Status.ToString() + ((licenseCacheLoad.Detail.Length > 0) ? (" (" + licenseCacheLoad.Detail + ")") : "");
		}
		LicenseCacheRecord record = licenseCacheLoad.Record;
		return "licenseId=" + record.LicenseId + " plan=" + record.Plan + " hint=" + record.KeyHint + " epoch=" + record.Epoch + " revoked=" + record.Revoked;
	}

	static LicenseGate()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
