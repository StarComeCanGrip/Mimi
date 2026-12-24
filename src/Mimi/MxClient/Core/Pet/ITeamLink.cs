using System.Threading;
using System.Threading.Tasks;

namespace MxClient.Core.Pet;

public interface ITeamLink
{
	bool InBattle { get; }

	bool CanSend { get; }

	bool Send(uint cmd, byte[] body, uint serial);

	Task<byte[]?> WaitAsync(uint[] cmds, int timeoutMs, CancellationToken ct);
}
