using BookingApp.Model.OwnerModel;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace BookingApp.Service.GuestService
{
    public class PieChartService
    {
        public byte[] GenerateRatingsPieCharts(IEnumerable<GuestRating> reviews)
        {

            if (!reviews.Any()) return null;

            var cleanlinessCounts = Enumerable.Range(1, 5)
                                            .GroupJoin(reviews, rating => rating, review => review.Cleanliness,
                                                       (rating, rGroup) => new { Rating = rating, Count = rGroup.Count() })
                                            .ToDictionary(x => x.Rating, x => x.Count);

            var ruleRespectCounts = Enumerable.Range(1, 5)
                                            .GroupJoin(reviews, rating => rating, review => review.RuleRespect,
                                                       (rating, rGroup) => new { Rating = rating, Count = rGroup.Count() })
                                            .ToDictionary(x => x.Rating, x => x.Count);

            int width = 800;
            int height = 500;

            using (var surface = SKSurface.Create(new SKImageInfo(width, height)))
            {
                var canvas = surface.Canvas;
                canvas.Clear(SKColors.White);

                var colors = new SKColor[]
                {
                    new SKColor(126, 13, 9),    // Ocena 1 (tamno crvena)
                    new SKColor(184, 22, 23),   // Ocena 2 (svetlo crvena)
                    new SKColor(132, 147, 125), // Ocena 3 (siva)
                    new SKColor(100, 140, 130), // Ocena 4 (svetlo zelena)
                    new SKColor(25, 74, 55)     // Ocena 5 (tamno zelena)
                };

                DrawSinglePieChart(canvas, cleanlinessCounts, new SKPoint(width / 4, height / 2), 150, "Cleanliness Ratings", colors);

                DrawSinglePieChart(canvas, ruleRespectCounts, new SKPoint(width * 3 / 4, height / 2), 150, "Rule Respect Ratings", colors);

                DrawCombinedLegend(canvas, width, height, colors);

                using (var image = surface.Snapshot())
                using (var data = image.Encode(SKEncodedImageFormat.Png, 100))
                {
                    return data.ToArray();
                }
            }
        }

        private void DrawSinglePieChart(SKCanvas canvas, Dictionary<int, int> data, SKPoint center, float radius, string title, SKColor[] colors)
        {
            float total = data.Values.Sum();
            float currentAngle = 0;

            var rect = new SKRect(center.X - radius, center.Y - radius, center.X + radius, center.Y + radius);

            int colorIndex = 0;
            foreach (var entry in data.OrderBy(e => e.Key))
            {
                float sweepAngle = (entry.Value / (total == 0 ? 1 : total)) * 360f;

                using (var paint = new SKPaint { Style = SKPaintStyle.Fill, IsAntialias = true, Color = colors[colorIndex % colors.Length] })
                {
                    canvas.DrawArc(rect, currentAngle, sweepAngle, true, paint);
                }

                if (entry.Value > 0)
                {
                    float midAngle = currentAngle + sweepAngle / 2;
                    float textRadius = radius * 0.7f;

                    float textX = center.X + (float)(textRadius * Math.Cos(midAngle * Math.PI / 180f));
                    float textY = center.Y + (float)(textRadius * Math.Sin(midAngle * Math.PI / 180f));

                    var percentage = (entry.Value / total) * 100;
                    if (percentage >= 5)
                    {
                        using (var textPaint = new SKPaint { Color = SKColors.White, TextSize = 18, IsAntialias = true, TextAlign = SKTextAlign.Center })
                        {
                            canvas.DrawText($"{percentage:F1}%", textX, textY, textPaint);
                        }
                    }
                }

                currentAngle += sweepAngle;
                colorIndex++;
            }

            using (var titlePaint = new SKPaint { Color = SKColors.Black, TextSize = 24, IsAntialias = true, TextAlign = SKTextAlign.Center })
            {
                canvas.DrawText(title, center.X, center.Y - radius - 20, titlePaint);
            }
        }

        private void DrawCombinedLegend(SKCanvas canvas, int width, int height, SKColor[] colors)
        {
            float legendY = height - 60;
            float legendX = width / 2;
            float lineHeight = 20;

            using (var titlePaint = new SKPaint { Color = SKColors.Black, TextSize = 18, IsAntialias = true, TextAlign = SKTextAlign.Center })
            {
                canvas.DrawText("Ratings", legendX, legendY - 20, titlePaint);
            }

            var legendItems = new List<string> { "Rating 1", "Rating 2", "Rating 3", "Rating 4", "Rating 5" };

            float itemStartX = legendX - (legendItems.Count * 120 / 2);
            for (int i = 0; i < legendItems.Count; i++)
            {
                using (var colorPaint = new SKPaint { Style = SKPaintStyle.Fill, IsAntialias = true, Color = colors[i % colors.Length] })
                {
                    canvas.DrawRect(itemStartX + i * 120, legendY, 15, 15, colorPaint);
                }
                using (var textPaint = new SKPaint { Color = SKColors.Black, TextSize = 16, IsAntialias = true, TextAlign = SKTextAlign.Left })
                {
                    canvas.DrawText(legendItems[i], itemStartX + i * 120 + 20, legendY + 12, textPaint);
                }
            }
        }
    }
}
