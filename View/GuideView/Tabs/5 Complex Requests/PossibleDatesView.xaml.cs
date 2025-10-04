using BookingApp.DTO.TouristDTO;
using BookingApp.Utill;
using BookingApp.ViewModels.GuideViewModel;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.View
{
    public partial class PossibleDatesView : Window, IKeyboardShortcuts
    {
        public PossibleDatesViewModel VM => DataContext as PossibleDatesViewModel;

        public PossibleDatesView(DateTime startDate, DateTime endDate, List<ComplexRequestPartDTO> otherAcceptedParts)
        {
            InitializeComponent();

            DataContext = new PossibleDatesViewModel(startDate, endDate, otherAcceptedParts);

            VM.RequestClose = () => this.DialogResult = true;

            VM.FocusListRequested += () =>
            {
                if (ListBoxStartTimes.Items.Count > 0)
                {
                    ListBoxStartTimes.SelectedIndex = 0;

                    var firstItem = (ListBoxItem)ListBoxStartTimes.ItemContainerGenerator.ContainerFromIndex(0);
                    if (firstItem != null)
                    {
                        firstItem.Focus();
                        Keyboard.Focus(firstItem);
                    }
                }
            };
        }

        public void ExecuteShortcut(Key key, ModifierKeys modifiers)
        {
            VM.ExecuteShortcut(key, modifiers);
        }
    }
}
