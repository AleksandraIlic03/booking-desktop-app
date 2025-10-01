using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using System.Collections.Generic;

public class ChartBuilder
{
    public PlotModel BuildBarChart(string title, List<string> labels, List<int> values)
    {
        var plotModel = new PlotModel
        {
            Title = title,
            TitleFontSize = 14,
            TitleFontWeight = FontWeights.Bold,
            PlotAreaBorderColor = OxyColors.Transparent
        };

        plotModel.Series.Add(CreateBarSeries(values));
        plotModel.Axes.Add(CreateCategoryAxis(labels));
        plotModel.Axes.Add(CreateValueAxis());

        return plotModel;
    }

    private static BarSeries CreateBarSeries(List<int> values)
    {
        var series = new BarSeries
        {
            Title = "Data",
            BarWidth = 12,
            FillColor = OxyColor.FromRgb(255, 183, 77),
            StrokeThickness = 1,
            StrokeColor = OxyColors.White
        };

        foreach (var value in values)
        {
            series.Items.Add(new BarItem { Value = value });
        }

        return series;
    }

    private static CategoryAxis CreateCategoryAxis(List<string> labels)
    {
        var axis = new CategoryAxis
        {
            Position = AxisPosition.Left,
            FontSize = 10,
            AxislineStyle = LineStyle.Solid,
            AxislineColor = OxyColors.Black,
            MajorGridlineStyle = LineStyle.None
        };

        foreach (var label in labels)
        {
            axis.Labels.Add(label);
        }

        return axis;
    }

    private static LinearAxis CreateValueAxis()
    {
        return new LinearAxis
        {
            Position = AxisPosition.Bottom,
            FontSize = 10,
            AxislineStyle = LineStyle.Solid,
            AxislineColor = OxyColors.Black,
            MinimumPadding = 0,
            AbsoluteMinimum = 0,
            MajorGridlineStyle = LineStyle.None
        };
    }
}
