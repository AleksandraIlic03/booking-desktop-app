using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Service.GuestService
{
    public class PieChartService
    {
        private readonly SKColor[] _ratingColors = new SKColor[]
        {
            new SKColor(126, 13, 9), new SKColor(184, 22, 23), new SKColor(132, 147, 125),
            new SKColor(100, 140, 130), new SKColor(25, 74, 55)
        };

        public byte[] GenerateRatingsPieCharts(IEnumerable<GuestRating> reviews)
        {
            if (!reviews.Any()) return null;
            var cleanlinessCounts = CountRatings(reviews.Where(r => r.Cleanliness.HasValue).Select(r => r.Cleanliness.Value));
            var ruleRespectCounts = CountRatings(reviews.Where(r => r.RuleRespect.HasValue).Select(r => r.RuleRespect.Value));
            return CreateChartImage(cleanlinessCounts, ruleRespectCounts);
        }

        private Dictionary<int, int> CountRatings(IEnumerable<int> ratings)
        {
            return Enumerable.Range(1, 5)
                .GroupJoin(ratings, rating => rating, r => r,
                           (rating, rGroup) => new { Rating = rating, Count = rGroup.Count() })
                .ToDictionary(x => x.Rating, x => x.Count);
        }

        private byte[] CreateChartImage(Dictionary<int, int> cleanlinessCounts, Dictionary<int, int> ruleRespectCounts)
        {
            int width = 800, height = 500;
            using (var surface = SKSurface.Create(new SKImageInfo(width, height)))
            {
                var canvas = surface.Canvas;
                canvas.Clear(SKColors.White);
                DrawSinglePieChart(canvas, cleanlinessCounts, new SKPoint(width / 4, height / 2), 150, "Cleanliness Ratings");
                DrawSinglePieChart(canvas, ruleRespectCounts, new SKPoint(width * 3 / 4, height / 2), 150, "Rule Respect Ratings");
                DrawLegend(canvas, width, height);
                using (var image = surface.Snapshot())
                using (var data = image.Encode(SKEncodedImageFormat.Png, 100))
                    return data.ToArray();
            }
        }

        private void DrawSinglePieChart(SKCanvas canvas, Dictionary<int, int> data, SKPoint center, float radius, string title)
        {
            var context = new PieChartContext(canvas, center, radius, data.Values.Sum());
            DrawPieSlices(data, context);
            DrawPieChartTitle(title, context);
        }

        private void DrawPieSlices(Dictionary<int, int> data, PieChartContext ctx)
        {
            float angle = 0;
            int colorIndex = 0;
            var rect = new SKRect(ctx.Center.X - ctx.Radius, ctx.Center.Y - ctx.Radius, ctx.Center.X + ctx.Radius, ctx.Center.Y + ctx.Radius);

            foreach (var entry in data.OrderBy(e => e.Key))
            {
                float sweep = (entry.Value / (ctx.Total == 0 ? 1 : ctx.Total)) * 360f;
                using (var paint = new SKPaint { Style = SKPaintStyle.Fill, IsAntialias = true, Color = _ratingColors[colorIndex % _ratingColors.Length] })
                    ctx.Canvas.DrawArc(rect, angle, sweep, true, paint);

                if (entry.Value > 0) DrawSliceText(entry.Value, angle, sweep, ctx);

                angle += sweep;
                colorIndex++;
            }
        }

        private void DrawSliceText(int value, float startAngle, float sweepAngle, PieChartContext ctx)
        {
            float perc = (value / ctx.Total) * 100;
            if (perc < 5) return;

            float mid = startAngle + sweepAngle / 2;
            float textRadius = ctx.Radius * 0.7f;
            float x = ctx.Center.X + (float)(textRadius * Math.Cos(mid * Math.PI / 180f));
            float y = ctx.Center.Y + (float)(textRadius * Math.Sin(mid * Math.PI / 180f));

            using (var textPaint = new SKPaint { Color = SKColors.White, TextSize = 18, IsAntialias = true, TextAlign = SKTextAlign.Center })
                ctx.Canvas.DrawText($"{perc:F1}%", x, y, textPaint);
        }

        private void DrawPieChartTitle(string title, PieChartContext ctx)
        {
            using (var paint = new SKPaint { Color = SKColors.Black, TextSize = 24, IsAntialias = true, TextAlign = SKTextAlign.Center })
                ctx.Canvas.DrawText(title, ctx.Center.X, ctx.Center.Y - ctx.Radius - 20, paint);
        }

        private void DrawLegend(SKCanvas canvas, int width, int height)
        {
            float legendY = height - 60;
            float legendX = width / 2;
            using (var titlePaint = new SKPaint { Color = SKColors.Black, TextSize = 18, IsAntialias = true, TextAlign = SKTextAlign.Center })
                canvas.DrawText("Ratings", legendX, legendY - 20, titlePaint);
            var legendItems = new[] { "Rating 1", "Rating 2", "Rating 3", "Rating 4", "Rating 5" };
            float itemStartX = legendX - (legendItems.Length * 120 / 2);
            for (int i = 0; i < legendItems.Length; i++)
            {
                using (var colorPaint = new SKPaint { Style = SKPaintStyle.Fill, IsAntialias = true, Color = _ratingColors[i] })
                    canvas.DrawRect(itemStartX + i * 120, legendY, 15, 15, colorPaint);
                using (var textPaint = new SKPaint { Color = SKColors.Black, TextSize = 16, IsAntialias = true, TextAlign = SKTextAlign.Left })
                    canvas.DrawText(legendItems[i], itemStartX + i * 120 + 20, legendY + 12, textPaint);
            }
        }
    }
}
