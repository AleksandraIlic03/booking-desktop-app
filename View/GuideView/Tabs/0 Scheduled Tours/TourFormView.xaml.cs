using BookingApp.Model.GuideModel;
using BookingApp.ViewModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace BookingApp.View
{
    public partial class TourFormView : Window
    {
        private readonly TourFormViewModel _viewModel;
        public Tour CreatedTour => _viewModel?.CreatedTour;

        public TourFormView(int guideId)
        {
            InitializeComponent();
            _viewModel = new TourFormViewModel(guideId);
            InitializeView();
            Title = "Create new tour";
        }

        public TourFormView(Tour selectedTour)
        {
            InitializeComponent();
            _viewModel = new TourFormViewModel(selectedTour);
            InitializeView();
            SetReadOnlyMode();
            Title = "View tour";
        }

        private void InitializeView()
        {
            DataContext = _viewModel;
            _viewModel.CloseRequested += OnCloseRequested;
            _viewModel.ValidationErrorOccurred += OnValidationError;
        }

        private void SetReadOnlyMode()
        {
            NameBox.IsEnabled = false;
            HourBox.IsEnabled = false;
            MinuteBox.IsEnabled = false;
            CityBox.IsEnabled = false;
            CountryBox.IsEnabled = false;
            DescriptionBox.IsEnabled = false;
            LanguageBox.IsEnabled = false;
            CapacityBox.IsEnabled = false;
            NewKPBox.IsEnabled = false;
            DateBox.IsEnabled = false;
            DateHourBox.IsEnabled = false;
            DateMinuteBox.IsEnabled = false;
            NewImageBox.IsEnabled = false;
            btnAddKP.Visibility = Visibility.Collapsed;
            btnAddDate.Visibility = Visibility.Collapsed;
            btnBrowseImage.Visibility = Visibility.Collapsed;
            btnAddImagePath.Visibility = Visibility.Collapsed;
            btnSave.Visibility = Visibility.Collapsed;
        }

        private void OnCloseRequested(bool dialogResult)
        {
            DialogResult = dialogResult;
            Close();
        }

        private void OnValidationError(string fieldName, string errorMessage)
        {
            var control = GetControlByFieldName(fieldName);
            if (control != null)
            {
                if (string.IsNullOrEmpty(errorMessage))
                    MarkValid(control);
                else
                    MarkInvalid(control, errorMessage);
            }
        }

        private Control GetControlByFieldName(string fieldName)
        {
            return fieldName switch
            {
                nameof(TourBasicInfo.TourName) => NameBox,
                nameof(TourBasicInfo.City) => CityBox,
                nameof(TourBasicInfo.Country) => CountryBox,
                nameof(TourBasicInfo.Capacity) => CapacityBox,
                nameof(TourDuration.DurationHours) => HourBox,
                nameof(TourDuration.DurationMinutes) => MinuteBox,
                nameof(KeyPointsManager.KeyPoints) => KeyPointBox,
                nameof(StartTimesManager.StartTimes) => StartTimeBox,
                _ => null
            };
        }

        private void MarkInvalid(Control control, string toolTipMessage)
        {
            control.BorderBrush = Brushes.Red;
            control.BorderThickness = new Thickness(2);
            control.ToolTip = toolTipMessage;
        }

        private void MarkValid(Control control)
        {
            control.ClearValue(Control.BorderBrushProperty);
            control.ClearValue(Control.BorderThicknessProperty);
            control.ClearValue(Control.ToolTipProperty);
        }
    }
}