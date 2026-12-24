using System;
using System.Buffers.Binary;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.UI.Wallpaper;

internal sealed class AnimatedWallpaperImage : IDisposable
{
	private readonly MemoryStream d6jAe8ApNs;

	private readonly Image rfaAi0ABlK;

	private readonly int[] V5dAFX6vbn;

	private int AEPA7JpEbx;

	private AnimatedWallpaperImage(MemoryStream P_0, Image P_1, int[] P_2)
	{
		d6jAe8ApNs = P_0;
		rfaAi0ABlK = P_1;
		V5dAFX6vbn = P_2;
	}

	[SpecialName]
	public bool ixxAJVgJLT()
	{
		return V5dAFX6vbn.Length > 1;
	}

	[SpecialName]
	public int UPSAY4nduQ()
	{
		if (!ixxAJVgJLT())
		{
			return 0;
		}
		return V5dAFX6vbn[AEPA7JpEbx];
	}

	public static AnimatedWallpaperImage S1HAroHLfW(string P_0)
	{
		AnimatedWallpaperImage result = default(AnimatedWallpaperImage);
		using (FileStream fileStream = File.OpenRead(P_0))
		{
			if (fileStream.Length > 20971520)
			{
				goto IL_01d0;
			}
			int num2 = 19;
			Span<byte> buffer = stackalloc byte[10];
			bool flag6 = default(bool);
			int num8 = default(int);
			bool flag5 = default(bool);
			bool flag = default(bool);
			int num10 = default(int);
			bool flag3 = default(bool);
			bool flag4 = default(bool);
			MemoryStream memoryStream = default(MemoryStream);
			Image image = default(Image);
			int num6 = default(int);
			int num7 = default(int);
			int num5 = default(int);
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					int num9;
					bool flag2;
					switch (num3)
					{
					case 1015:
						continue;
					case 5:
						if (buffer[1] == 216)
						{
							goto default;
						}
						goto IL_02ca;
					case 13:
						flag6 = true;
						goto case 3;
					case 26:
					case 27:
						throw new InvalidDataException("GIF 尺寸过大，请选用 1920×1080 以内的素材。");
					case 14:
						num8 = BinaryPrimitives.ReadUInt16LittleEndian(buffer.Slice(8, 2));
						goto case 18;
					case 16:
						if (flag5)
						{
							goto IL_01f2;
						}
						if (num8 <= 1920)
						{
							goto case 4;
						}
						goto case 9;
					case 7:
						goto end_IL_002b;
					case 3:
					case 17:
						flag5 = flag6;
						goto case 16;
					case 24:
						if (flag)
						{
							num3 = 35;
							goto case 22;
						}
						goto case 10;
					case 1:
						if (buffer[0] == 137)
						{
							goto case 15;
						}
						num9 = 0;
						goto IL_02c4;
					case 2:
						flag2 = false;
						goto IL_01c1;
					case 25:
						flag = buffer.Slice(0, 6).SequenceEqual("GIF87a"u8);
						goto case 1;
					case 6:
						throw new InvalidDataException("请选择 JPG、PNG 或 GIF 图片。");
					case 22:
					case 35:
						if (!flag)
						{
							goto IL_00f9;
						}
						num10 = BinaryPrimitives.ReadUInt16LittleEndian(buffer.Slice(6, 2));
						goto case 14;
					case 23:
						break;
					case 19:
						if (fileStream.Length < buffer.Length)
						{
							throw new InvalidDataException("请选择有效的背景图片。");
						}
						fileStream.ReadExactly(buffer);
						goto case 12;
					case 10:
						if (flag3)
						{
							goto case 22;
						}
						goto case 21;
					case 15:
						num9 = (buffer.Slice(1, 7).SequenceEqual(new byte[7] { 80, 78, 71, 13, 10, 26, 10 }) ? 1 : 0);
						goto IL_02c4;
					case 18:
						if (num10 <= 1920 && num10 != 0)
						{
							flag6 = false;
							goto case 3;
						}
						goto case 13;
					case 4:
						if (num8 != 0)
						{
							goto case 2;
						}
						goto case 9;
					case 21:
						if (!flag4)
						{
							goto case 6;
						}
						goto case 22;
					case 12:
						if (!buffer.Slice(0, 6).SequenceEqual("GIF89a"u8))
						{
							goto case 25;
						}
						goto case 0;
					case 9:
					case 20:
						flag2 = true;
						goto IL_01c1;
					default:
						flag4 = buffer[2] == byte.MaxValue;
						goto case 24;
					case 0:
						flag = true;
						goto case 1;
					case 8:
						{
							try
							{
								fileStream.Position = 0L;
								while (true)
								{
									fileStream.CopyTo(memoryStream);
									while (true)
									{
										IL_039f:
										memoryStream.Position = 0L;
										image = Image.FromStream(memoryStream, useEmbeddedColorManagement: false, flag);
										if (!flag || !image.FrameDimensionsList.Contains(FrameDimension.Time.Guid))
										{
											goto IL_0439;
										}
										int frameCount = image.GetFrameCount(FrameDimension.Time);
										while (frameCount >= 2)
										{
											if (!image.PropertyIdList.Contains(20736))
											{
												goto IL_042b;
											}
											PropertyItem? propertyItem = image.GetPropertyItem(20736);
											if (propertyItem == null)
											{
												goto IL_04e7;
											}
											object obj = propertyItem.Value;
											goto IL_04ef;
											IL_04ef:
											byte[] array = (byte[])obj;
											while (true)
											{
												IL_0491:
												int[] array2 = new int[frameCount];
												int num4 = 28;
												while (true)
												{
													switch (num4)
													{
													case 1008:
														break;
													case 2:
														goto end_IL_02e9;
													case 11:
														if (num6 > array.Length - 4)
														{
															goto case 8;
														}
														num7 = BinaryPrimitives.ReadInt32LittleEndian(array.AsSpan(num6, 4));
														goto case 6;
													case 14:
														goto IL_0383;
													case 9:
														result = new AnimatedWallpaperImage(memoryStream, image, array2);
														return result;
													case 16:
														goto IL_039f;
													case 10:
														goto end_IL_0383;
													case 3:
														if (num5 >= frameCount)
														{
															image.SelectActiveFrame(FrameDimension.Time, 0);
															goto case 9;
														}
														goto case 15;
													case 15:
														num6 = num5 * 4;
														goto case 13;
													case 13:
														if (array != null)
														{
															num4 = 11;
															goto case 11;
														}
														goto case 8;
													case 12:
														num5++;
														num4 = 3;
														goto case 3;
													case 28:
														num5 = 0;
														goto case 3;
													case 20:
														goto IL_042b;
													case 8:
														num7 = 0;
														goto case 6;
													case 7:
														goto IL_0439;
													case 17:
														goto end_IL_039f;
													case 19:
														goto IL_0491;
													case 1:
														goto IL_04b4;
													case 4:
														goto IL_04bf;
													default:
														goto IL_04e7;
													case 6:
														array2[num5] = ((num7 <= 0) ? 100 : (Math.Clamp(num7, 4, 65535) * 10));
														goto case 12;
													case 0:
													case 5:
														goto end_IL_0471;
													}
													continue;
													end_IL_02e9:
													break;
												}
												break;
											}
											goto IL_035b;
											IL_042b:
											obj = null;
											goto IL_04ef;
											IL_04e7:
											obj = null;
											goto IL_04ef;
											end_IL_0383:
											break;
											IL_0383:;
										}
										goto IL_03aa;
										IL_035b:
										if (image.Height > 12000 || (long)image.Width * (long)image.Height > 50000000)
										{
											goto IL_04b4;
										}
										goto IL_04bf;
										IL_04b4:
										throw new InvalidDataException("静态图片尺寸过大，请先缩小再导入。");
										IL_04bf:
										AnimatedWallpaperImage fWsu00AxmDdZNl7iUIB = X9uA5exuhs(image, memoryStream);
										image.Dispose();
										if (fWsu00AxmDdZNl7iUIB.d6jAe8ApNs != memoryStream)
										{
											memoryStream.Dispose();
										}
										result = fWsu00AxmDdZNl7iUIB;
										return result;
										IL_0439:
										frameCount = 1;
										goto IL_03aa;
										IL_03aa:
										if (image.Width <= 12000)
										{
											goto IL_035b;
										}
										goto IL_04b4;
										end_IL_039f:
										break;
									}
									continue;
									end_IL_0471:
									break;
								}
							}
							catch
							{
								image?.Dispose();
								memoryStream.Dispose();
								throw;
							}
							goto end_IL_002a;
						}
						IL_02c4:
						flag3 = (byte)num9 != 0;
						if (buffer[0] == byte.MaxValue)
						{
							goto case 5;
						}
						goto IL_02ca;
						IL_02ca:
						flag4 = false;
						goto case 24;
						IL_01c1:
						flag5 = flag2;
						goto IL_01f2;
						IL_01f2:
						if (flag5 || num10 * num8 > 2073600)
						{
							goto case 26;
						}
						goto IL_00f9;
						IL_00f9:
						memoryStream = new MemoryStream((int)fileStream.Length);
						goto end_IL_002b;
					}
					goto IL_01d0;
					end_IL_002b:
					break;
				}
				image = null;
				num2 = 8;
				continue;
				end_IL_002a:
				break;
			}
			goto end_IL_0014;
			IL_01d0:
			throw new InvalidDataException("请选择 20 MB 以内的背景图片。");
			end_IL_0014:;
		}
		return result;
	}

	private static AnimatedWallpaperImage X9uA5exuhs(Image P_0, MemoryStream P_1)
	{
		double num2 = Math.Min(1.0, Math.Min(2160.0 / (double)P_0.Width, 1360.0 / (double)P_0.Height));
		int width = Math.Max(1, (int)Math.Round((double)P_0.Width * num2));
		int height = Math.Max(1, (int)Math.Round((double)P_0.Height * num2));
		Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppPArgb);
		MemoryStream memoryStream;
		if (!(num2 < 1.0))
		{
			memoryStream = P_1;
		}
		else
		{
			memoryStream = new MemoryStream();
		}
		MemoryStream memoryStream2 = memoryStream;
		try
		{
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.CompositingMode = CompositingMode.SourceCopy;
				graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
				using ImageAttributes imageAttributes = new ImageAttributes();
				imageAttributes.SetWrapMode(WrapMode.TileFlipXY);
				graphics.DrawImage(P_0, new Rectangle(0, 0, width, height), 0, 0, P_0.Width, P_0.Height, GraphicsUnit.Pixel, imageAttributes);
			}
			if (memoryStream2 != P_1)
			{
				bitmap.Save(memoryStream2, ImageFormat.Png);
			}
			return new AnimatedWallpaperImage(memoryStream2, bitmap, Array.Empty<int>());
		}
		catch
		{
			if (memoryStream2 != P_1)
			{
				memoryStream2.Dispose();
			}
			bitmap.Dispose();
			throw;
		}
	}

	public void uKOALwgD6C(string P_0)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(P_0));
		string text = P_0 + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			using (FileStream stream = new FileStream(text, FileMode.CreateNew, FileAccess.Write))
			{
				d6jAe8ApNs.WriteTo(stream);
			}
			File.Move(text, P_0, overwrite: true);
		}
		finally
		{
			File.Delete(text);
		}
	}

	public void pIiA8cBBik()
	{
		if (ixxAJVgJLT())
		{
			AEPA7JpEbx = (AEPA7JpEbx + 1) % V5dAFX6vbn.Length;
			rfaAi0ABlK.SelectActiveFrame(FrameDimension.Time, AEPA7JpEbx);
		}
	}

	public void usxAOgDQ07(Graphics P_0, int P_1, int P_2)
	{
		V35ADfaqEF(P_0, rfaAi0ABlK, P_1, P_2);
	}

	internal static void V35ADfaqEF(Graphics P_0, Image P_1, int P_2, int P_3)
	{
		if (P_2 > 0)
		{
			if (P_3 > 0)
			{
				float num2 = Math.Max((float)P_2 / (float)P_1.Width, (float)P_3 / (float)P_1.Height);
				float num3 = (float)P_1.Width * num2;
				float num4 = (float)P_1.Height * num2;
				RectangleF rect = new RectangleF(((float)P_2 - num3) / 2f, ((float)P_3 - num4) / 2f, num3, num4);
				P_0.DrawImage(P_1, rect);
			}
		}
	}

	public void Dispose()
	{
		rfaAi0ABlK.Dispose();
		d6jAe8ApNs.Dispose();
	}

	static AnimatedWallpaperImage()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
