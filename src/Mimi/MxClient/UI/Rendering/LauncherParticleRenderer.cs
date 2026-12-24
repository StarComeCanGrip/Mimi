using System;
using System.Drawing;

namespace MxClient.UI.Rendering;

internal static partial class LauncherParticleRenderer
{
	private struct Snowflake
	{
		public float X;
		public float Y;
		public float Radius;
		public float Speed;
		public float Drift;
		public float Sway;
		public float Phase;
		public int Alpha;

		public Snowflake(float x, float y, float radius, float speed, float drift, float sway, float phase, int alpha)
		{
			X = x;
			Y = y;
			Radius = radius;
			Speed = speed;
			Drift = drift;
			Sway = sway;
			Phase = phase;
			Alpha = alpha;
		}
	}

	private static readonly Snowflake[] Snowflakes = CreateSnowflakes();

	public static void DrawSnow(Graphics graphics, float width, float height, double elapsedSeconds)
	{
		if (width <= 0f || height <= 0f || !double.IsFinite(elapsedSeconds))
			return;

		elapsedSeconds = Math.Max(0d, elapsedSeconds);
		using SolidBrush brush = new(Color.White);
		foreach (Snowflake snowflake in Snowflakes)
		{
			double x = snowflake.X * width + elapsedSeconds * snowflake.Drift + Math.Sin(elapsedSeconds * 0.42 + snowflake.Phase) * snowflake.Sway;
			double y = snowflake.Y * height + elapsedSeconds * snowflake.Speed;
			float drawX = (float)(x % (width + 12f)) - 6f;
			float drawY = (float)(y % (height + 12f)) - 6f;
			brush.Color = Color.FromArgb(snowflake.Alpha, Color.White);
			graphics.FillEllipse(brush, drawX - snowflake.Radius, drawY - snowflake.Radius, snowflake.Radius * 2f, snowflake.Radius * 2f);
		}
	}

	private static Snowflake[] CreateSnowflakes()
	{
		Random random = new(3716003);
		Snowflake[] snowflakes = new Snowflake[76];
		for (int index = 0; index < snowflakes.Length; index++)
		{
			float variation = (float)random.NextDouble();
			snowflakes[index] = new Snowflake(
				(float)random.NextDouble(),
				(float)random.NextDouble(),
				0.65f + variation * 1.65f,
				16f + variation * 46f,
				2f + variation * 8f,
				5f + (float)random.NextDouble() * 15f,
				(float)random.NextDouble() * (float)(Math.PI * 2),
				85 + (int)(variation * 145f));
		}
		return snowflakes;
	}
}
