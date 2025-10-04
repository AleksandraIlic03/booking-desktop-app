using BookingApp.Localization;
using QuestPDF.Infrastructure;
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
        public void ChangeLanguage(string lang)
        {
            TranslationSource.Instance.CurrentCulture = new System.Globalization.CultureInfo(lang);
        }

        public string GetCurrentLanguage()
        {
            return TranslationSource.Instance.CurrentCulture?.Name ?? "en-US";
        }

        public void ChangeTheme(string themeName)
        {
            // Očisti stare resurse
            Resources.MergedDictionaries.Clear();

            // Učitaj novi ResourceDictionary
            var dict = new ResourceDictionary();
            switch (themeName)
            {
                case "Dark":
                    dict.Source = new Uri("Themes/DarkTheme.xaml", UriKind.Relative);
                    break;
                default:
                    dict.Source = new Uri("Themes/LightTheme.xaml", UriKind.Relative);
                    break;
            }

            Resources.MergedDictionaries.Add(dict);
        }

        public string GetCurrentTheme()
        {
            if (Resources.MergedDictionaries.Count == 0)
                return "Light";

            var source = Resources.MergedDictionaries[0].Source.ToString();
            return source.Contains("Dark") ? "Dark" : "Light";
        }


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
