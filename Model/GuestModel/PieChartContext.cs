using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Model.GuestModel
{
    public class PieChartContext
    {
        public SKCanvas Canvas { get; }
        public SKPoint Center { get; }
        public float Radius { get; }
        public float Total { get; }

        public PieChartContext(SKCanvas canvas, SKPoint center, float radius, float total)
        {
            Canvas = canvas;
            Center = center;
            Radius = radius;
            Total = total;
        }
    }
}
