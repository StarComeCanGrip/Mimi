using System;
using System.Windows.Forms;
using MxClient.UI.Recovered;

namespace MxClient.UI.Rendering;

internal sealed class AnimationFrameTicker : IDisposable
{
	private readonly Timer selectionTimer;
	private readonly Action<int> selectionChanged;
	private int pendingIndex = -1;
	private bool selectionWasApplied;

	public int GetPendingIndex() => pendingIndex;

	public bool WasSelectionApplied() => selectionWasApplied;

	public AnimationFrameTicker(Action<int> selectionChanged)
	{
		this.selectionChanged = selectionChanged;
		selectionTimer = new Timer { Interval = 400 };
		selectionTimer.Tick += OnSelectionTimerTick;
	}

	public void ScheduleCardSelection(BattlePetCardViewModel[]? cards, int cardIndex)
	{
		CancelPendingSelection();
		if (cards == null || cardIndex < 0 || cardIndex >= cards.Length)
			return;

		BattlePetCardViewModel? card = cards[cardIndex];
		if (card == null || card.IsPlaceholder)
			return;

		pendingIndex = cardIndex;
		selectionTimer.Start();
	}

	public void CancelPendingSelection()
	{
		if (pendingIndex < 0)
			return;

		selectionTimer.Stop();
		pendingIndex = -1;
		if (selectionWasApplied)
		{
			selectionWasApplied = false;
			selectionChanged(-1);
		}
	}

	private void OnSelectionTimerTick(object? sender, EventArgs e)
	{
		selectionTimer.Stop();
		if (pendingIndex < 0)
			return;

		selectionWasApplied = true;
		selectionChanged(pendingIndex);
	}

	public void Dispose()
	{
		pendingIndex = -1;
		selectionWasApplied = false;
		selectionTimer.Dispose();
	}
}
