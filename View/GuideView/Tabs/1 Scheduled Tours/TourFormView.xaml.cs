using BookingApp.DTO.GuideDTO;
using BookingApp.ViewModels;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace BookingApp.View
{
    public partial class TourFormView : Window
    {
        public TourFormViewModel _vm;
        public TourDTO CreatedTour => _vm?.CreatedTour;

        public TourFormView(TourDTO? existingTour = null, bool isEnabled = true)
        {
            InitializeComponent();
            _vm = new TourFormViewModel(existingTour, isEnabled);
            InitializeView();
            Title = "Create new tour";
            _vm.FocusListRequested += listName =>
            {
                switch (listName)
                {
                    case "KeyPoints":
                        FocusFirstItem(KeyPointBox);
                        break;
                    case "StartTimes":
                        FocusFirstItem(StartTimeBox);
                        break;
                    case "Images":
                        FocusFirstItem(ImageListBox);
                        break;
                }
            };
        }

        private void InitializeView()
        {
            DataContext = _vm;
            _vm.CloseRequested += OnCloseRequested;
            _vm.ValidationErrorOccurred += OnValidationError;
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
                "TourName" => NameBox,
                "City" => CityBox,
                "Country" => CountryBox,
                "Capacity" => CapacityBox,
                "DurationHours" => HourBox,
                "DurationMinutes" => MinuteBox,
                "KeyPoints" => KeyPointBox,
                "StartTimes" => StartTimeBox,
                _ => null
            };
        }
        private void OnValidationErrorHandler(object sender, ValidationErrorEventArgs e)
        {
            if (e.Action == ValidationErrorEventAction.Added)
            {
                MarkInvalid((Control)sender, "Invalid number");
            }
            else
            {
                MarkValid((Control)sender);
            }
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

        private void FocusFirstItem(ListBox listBox)
        {
            if (listBox.Items.Count > 0)
            {
                listBox.SelectedIndex = 0;
                listBox.Dispatcher.BeginInvoke(new Action(() =>
                {
                    var firstItem = (ListBoxItem)listBox.ItemContainerGenerator.ContainerFromIndex(0);
                    firstItem?.Focus();
                    Keyboard.Focus(firstItem);
                }));
            }
        }
    }
}