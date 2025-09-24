using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using QuestPDF.Infrastructure;

namespace BookingApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {

        public static bool AreTooltipsEnabled { get; set; } = true;

        public static void UpdateTooltipsState()
        {
            ToolTipService.IsEnabledProperty.OverrideMetadata(
                typeof(FrameworkElement),
                new FrameworkPropertyMetadata(AreTooltipsEnabled));
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            QuestPDF.Settings.License = LicenseType.Community;
            UpdateTooltipsState();
        }

      



    }
}
