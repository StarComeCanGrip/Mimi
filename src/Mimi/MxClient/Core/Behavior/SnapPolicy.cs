using System;
using System.Collections.Generic;
using System.Drawing;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class SnapPolicy
{
	public const int DefaultThreshold = 12;

	public static SnapResult Evaluate(Rectangle window, Rectangle work, int threshold = 12)
	{
		if (threshold < 0)
		{
			threshold = 0;
		}
		SnapEdges snapEdges = SnapEdges.None;
		int x = window.X;
		int y = window.Y;
		if (window.Width < work.Width)
		{
			if (Math.Abs(window.Left - work.Left) > threshold)
			{
				if (Math.Abs(window.Right - work.Right) <= threshold)
				{
					x = work.Right - window.Width;
					snapEdges |= SnapEdges.Right;
				}
			}
			else
			{
				x = work.Left;
				snapEdges |= SnapEdges.Left;
			}
		}
		if (window.Height < work.Height)
		{
			if (Math.Abs(window.Top - work.Top) <= threshold)
			{
				y = work.Top;
				snapEdges |= SnapEdges.Top;
			}
			else if (Math.Abs(window.Bottom - work.Bottom) <= threshold)
			{
				y = work.Bottom - window.Height;
				snapEdges |= SnapEdges.Bottom;
			}
		}
		return new SnapResult(new Point(x, y), snapEdges);
	}

	public static string Describe(SnapEdges edges)
	{
		if (edges == SnapEdges.None)
		{
			return "";
		}
		List<string> list = new List<string>(4);
		if (!edges.HasFlag(SnapEdges.Left))
		{
		}
		else
		{
			list.Add("左");
		}
		if (edges.HasFlag(SnapEdges.Right))
		{
			list.Add("右");
		}
		if (edges.HasFlag(SnapEdges.Top))
		{
			list.Add("上");
		}
		if (edges.HasFlag(SnapEdges.Bottom))
		{
			list.Add("下");
		}
		return "已贴边：" + string.Join("", list);
	}

	static SnapPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
