using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows;

namespace BookingApp.Service.OwnerService.OwnerHelper
{
    public  class HelpContentService
    {
        public void RenderHelpContent(Panel container, string topic)
        {
            container.Children.Clear();
            string icon = GetTopicIcon(topic);
            AddTextBlock(container, $"{icon} {topic}", 20, true);
            AddTextBlock(container, GetHelpText(topic), 14);
        }

        private void AddTextBlock(Panel container, string text, double fontSize, bool isBold = false)
        {
            container.Children.Add(new TextBlock
            {
                Text = text,
                FontSize = fontSize,
                FontWeight = isBold ? FontWeights.Bold : FontWeights.Normal,
                Foreground = isBold ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#659BB9")) : Brushes.Black,
                Margin = new Thickness(0, 0, 0, 10),
                TextWrapping = TextWrapping.Wrap
            });
        }

        private string GetTopicIcon(string topic) => HelpContentProvider.GetTopicIcon(topic);
        private string GetHelpText(string topic) => HelpContentProvider.GetHelpText(topic);
    }
}
