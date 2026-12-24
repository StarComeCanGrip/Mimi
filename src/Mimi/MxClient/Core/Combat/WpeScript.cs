using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class WpeScript
{

	public string Name { get; init; }

	public ushort Scene { get; private set; }

	public List<WpeStep> Steps { get; }

	public static WpeScript? Load(string path)
	{
		if (File.Exists(path))
		{
			try
			{
				WpeScript wpeScript = new WpeScript
				{
					Name = Path.GetFileNameWithoutExtension(path)
				};
				string[] array = File.ReadAllLines(path, Encoding.UTF8);
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i].Trim();
					if (text.Length != 0)
					{
						if (text.StartsWith("System_进入场景(", StringComparison.Ordinal))
						{
							int num2 = text.IndexOf('(') + 1;
							int num3 = text.IndexOf(')', num2);
							if (num3 > num2)
							{
								int num4 = num2;
								if (ushort.TryParse(text.Substring(num4, num3 - num4), out var result))
								{
									wpeScript.Scene = result;
									wpeScript.Steps.Add(new WpeStep(WpeStepKind.Scene, 0u, null, 0, 0, result));
								}
							}
						}
						else if (!text.StartsWith("System_开始循环[", StringComparison.Ordinal))
						{
							if (!text.StartsWith("System_结束循环", StringComparison.Ordinal))
							{
								if (text.StartsWith("封包┆", StringComparison.Ordinal))
								{
									string[] array2 = text.Split('┆');
									if (array2.Length >= 4)
									{
										string text2 = array2[1].Trim();
										if (text2.StartsWith("System_进入场景(", StringComparison.Ordinal))
										{
											int num5 = text2.IndexOf('(') + 1;
											int num6 = text2.IndexOf(')', num5);
											if (num6 > num5)
											{
												int num4 = num5;
												if (ushort.TryParse(text2.Substring(num4, num6 - num4), out var result2))
												{
													wpeScript.Scene = result2;
													wpeScript.Steps.Add(new WpeStep(WpeStepKind.Scene, 0u, null, 0, 0, result2));
												}
											}
										}
										else if (!text2.StartsWith("System_开始循环[", StringComparison.Ordinal))
										{
											if (text2.StartsWith("System_结束循环", StringComparison.Ordinal))
											{
												wpeScript.Steps.Add(new WpeStep(WpeStepKind.LoopEnd, 0u, null, 0, 0, 0));
											}
											else if (text2.All(Uri.IsHexDigit))
											{
												int result3 = 0;
												if (array2.Length > 3)
												{
													int.TryParse(array2[3], out result3);
												}
												byte[] array3 = UvVHiPTZ8Ce(text2);
												if (array3 != null && array3.Length >= 20 && array3[0] == 149 && array3[1] == 39)
												{
													uint cmd = (uint)((array3[4] << 24) | (array3[5] << 16) | (array3[6] << 8) | array3[7]);
													int num8 = (array3[18] << 8) | array3[19];
													if (num8 >= 0 && 20 + num8 <= array3.Length)
													{
														byte[] array4 = new byte[num8];
														Array.Copy(array3, 20, array4, 0, num8);
														wpeScript.Steps.Add(new WpeStep(WpeStepKind.Frame, cmd, array4, Math.Max(0, result3), 0, 0, array3));
													}
												}
											}
										}
										else
										{
											int num9 = text2.IndexOf('[') + 1;
											int num10 = text2.IndexOf(']', num9);
											if (num10 > num9)
											{
												int num4 = num9;
												if (int.TryParse(text2.Substring(num4, num10 - num4), out var result4) && result4 > 0)
												{
													wpeScript.Steps.Add(new WpeStep(WpeStepKind.LoopStart, 0u, null, 0, Math.Min(result4, 50), 0));
												}
											}
										}
									}
								}
							}
							else
							{
								wpeScript.Steps.Add(new WpeStep(WpeStepKind.LoopEnd, 0u, null, 0, 0, 0));
							}
						}
						else
						{
							int num11 = text.IndexOf('[') + 1;
							int num12 = text.IndexOf(']', num11);
							if (num12 > num11)
							{
								int num4 = num11;
								if (int.TryParse(text.Substring(num4, num12 - num4), out var result5) && result5 > 0)
								{
									wpeScript.Steps.Add(new WpeStep(WpeStepKind.LoopStart, 0u, null, 0, Math.Min(result5, 50), 0));
								}
							}
						}
					}
				}
				return wpeScript;
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	public List<WpeStep> Expand()
	{
		List<WpeStep> list = new List<WpeStep>();
		Stack<(int, int)> stack = new Stack<(int, int)>();
		foreach (WpeStep step in Steps)
		{
			switch (step.Kind)
			{
			case WpeStepKind.LoopEnd:
				if (stack.Count == 0)
				{
					break;
				}
				var (num3, num4) = stack.Pop();
				if (num4 > 1 && list.Count > num3)
				{
					List<WpeStep> range = list.GetRange(num3, list.Count - num3);
					for (int i = 1; i < num4; i++)
					{
						list.AddRange(range);
					}
				}
				break;
			case WpeStepKind.Frame:
				list.Add(step);
				break;
			case WpeStepKind.LoopStart:
				stack.Push((list.Count, Math.Max(0, step.Count)));
				break;
			}
		}
		return list;
	}

	private static byte[]? UvVHiPTZ8Ce(string P_0)
	{
		try
		{
			if (P_0.Length == 0 || (P_0.Length & 1) != 0)
			{
				return null;
			}
			byte[] array = new byte[P_0.Length / 2];
			int num = 0;
			while (num < array.Length)
			{
				array[num] = byte.Parse(P_0.AsSpan(num * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
				num++;
			}
			return array;
		}
		catch
		{
			return null;
		}
	}

	public WpeScript()
	{
		this.Name = "";
		this.Steps = new List<WpeStep>();
	}

	static WpeScript()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
