using Microsoft.Maui.Graphics;

namespace maui_met_graph_test;

/// <summary>
/// Draws monthly rainfall bars (left axis) with max and min temperature lines (right axis).
/// Draws nothing until <see cref="Data"/> is set.
/// </summary>
public sealed class ClimateChartDrawable : IDrawable
{
	static readonly string[] Months =
		["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sept", "Oct", "Nov", "Dec"];

	static readonly Color RainColor = Color.FromArgb("#87CEFA");

	// Space around the plot area for the title, tick labels and axis titles.
	const float MarginLeft = 64, MarginRight = 76, MarginTop = 52, MarginBottom = 64;

	public MonthlyClimatology? Data { get; set; }

	public void Draw(ICanvas canvas, RectF dirtyRect)
	{
		if (Data is not { } d) return;

		float width = dirtyRect.Width, height = dirtyRect.Height;
		float left = MarginLeft, right = width - MarginRight;
		float top = MarginTop, bottom = height - MarginBottom;
		float slot = (right - left) / 12; // horizontal space per month

		// Axis ranges come from the data: rain rounds up to a multiple of 20 mm, temperature gets
		// 1 °C of headroom either side.
		double rainMax = Math.Max(20, Math.Ceiling(d.RainMm.Max() / 20) * 20);
		double tempMin = Math.Floor(d.MinTempC.Min()) - 1;
		double tempMax = Math.Ceiling(d.MaxTempC.Max()) + 1;

		float RainY(double mm) => bottom - (float)(mm / rainMax) * (bottom - top);
		float TempY(double c) => bottom - (float)((c - tempMin) / (tempMax - tempMin)) * (bottom - top);
		float CenterX(int month) => left + (month + 0.5f) * slot;

		// Title
		canvas.FontColor = Colors.Black;
		canvas.FontSize = 20;
		canvas.DrawString($"Long term average data for years : {d.FirstYear}- {d.LastYear}",
			0, 8, width, 30, HorizontalAlignment.Center, VerticalAlignment.Center);

		// Rainfall bars
		canvas.FillColor = RainColor;
		for (var i = 0; i < 12; i++)
		{
			var y = RainY(d.RainMm[i]);
			canvas.FillRectangle(left + i * slot + slot * 0.1f, y, slot * 0.8f, bottom - y);
		}

		// Temperature lines, drawn over the bars
		canvas.StrokeSize = 2;
		canvas.StrokeColor = Colors.Red;
		canvas.DrawPath(Spline(Points(d.MaxTempC, CenterX, TempY)));
		canvas.StrokeColor = Colors.Orange;
		canvas.DrawPath(Spline(Points(d.MinTempC, CenterX, TempY)));

		// Month axis: baseline, tick marks between months, labels
		canvas.StrokeSize = 1;
		canvas.StrokeColor = Colors.Black;
		canvas.DrawLine(left, bottom, right, bottom);
		for (var i = 0; i <= 12; i++)
			canvas.DrawLine(left + i * slot, bottom, left + i * slot, bottom + 5);

		canvas.FontSize = 14;
		for (var i = 0; i < 12; i++)
			canvas.DrawString(Months[i], left + i * slot, bottom + 8, slot, 20,
				HorizontalAlignment.Center, VerticalAlignment.Top);

		// Rainfall ticks (left), temperature ticks (right)
		for (double mm = 0; mm <= rainMax; mm += 20)
			canvas.DrawString($"{mm:0}", 0, RainY(mm) - 10, left - 8, 20,
				HorizontalAlignment.Right, VerticalAlignment.Center);
		for (var t = Math.Ceiling(tempMin / 10) * 10; t <= tempMax; t += 10)
			canvas.DrawString($"{t:0}", right + 8, TempY(t) - 10, MarginRight - 8, 20,
				HorizontalAlignment.Left, VerticalAlignment.Center);

		// Axis titles
		canvas.FontSize = 16;
		canvas.DrawString("Month", left, bottom + 30, right - left, 22,
			HorizontalAlignment.Center, VerticalAlignment.Center);
		DrawRotated(canvas, "Rainfall", 14, (top + bottom) / 2, -90);
		DrawRotated(canvas, "Temperature", width - 14, (top + bottom) / 2, 90);
	}

	static PointF[] Points(double[] values, Func<int, float> x, Func<double, float> y) =>
		values.Select((v, i) => new PointF(x(i), y(v))).ToArray();

	/// <summary>Smooth curve through the points (Catmull-Rom converted to cubic Béziers).</summary>
	static PathF Spline(PointF[] p)
	{
		var path = new PathF();
		path.MoveTo(p[0]);
		for (var i = 0; i < p.Length - 1; i++)
		{
			PointF p0 = p[Math.Max(i - 1, 0)], p1 = p[i], p2 = p[i + 1], p3 = p[Math.Min(i + 2, p.Length - 1)];
			path.CurveTo(
				p1.X + (p2.X - p0.X) / 6, p1.Y + (p2.Y - p0.Y) / 6,
				p2.X - (p3.X - p1.X) / 6, p2.Y - (p3.Y - p1.Y) / 6,
				p2.X, p2.Y);
		}
		return path;
	}

	static void DrawRotated(ICanvas canvas, string text, float cx, float cy, float degrees)
	{
		canvas.SaveState();
		canvas.Rotate(degrees, cx, cy);
		canvas.DrawString(text, cx - 60, cy - 10, 120, 20,
			HorizontalAlignment.Center, VerticalAlignment.Center);
		canvas.RestoreState();
	}
}
