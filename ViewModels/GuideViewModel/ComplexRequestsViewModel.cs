using BookingApp.DTO.GuideDTO;
using BookingApp.Service.GuideService;
using BookingApp.Utill;
using BookingApp.View;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.ViewModels.GuideViewModel
{
    public class ComplexRequestsViewModel : INotifyPropertyChanged
    {
        private ComplexTourRequestDTO _selectedComplexRequest;

        public ObservableCollection<ComplexTourRequestDTO> ComplexRequests { get; set; }

        public ComplexTourRequestDTO SelectedComplexRequest
        {
            get => _selectedComplexRequest;
            set
            {
                if (_selectedComplexRequest != value)
                {
                    _selectedComplexRequest = value;
                    OnPropertyChanged();
                    OpenCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public RelayCommand<object> OpenCommand { get; set; }
        public event Action FocusListRequested;

        public ComplexRequestsViewModel()
        {
            ComplexRequests = ComplexTourRequestDTO.CreateMockList();

            OpenCommand = new RelayCommand<object>(
                _ => OpenSelectedRequest(),
                _ => SelectedComplexRequest != null
            );
        }

        private void OpenSelectedRequest()
        {
            if (SelectedComplexRequest != null)
            {
                var complexRequestPartPage = new ComplexRequestPartView(
                    new ObservableCollection<TourRequestDTO>(SelectedComplexRequest.SubRequests)
                );

                Navigator.Navigate(complexRequestPartPage);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
        public void FocusListAndSelectFirst()
        {
            FocusListRequested?.Invoke();
        }

        public void ExecuteShortcut(Key key, ModifierKeys modifiers)
        {
            if (key == Key.O && modifiers == ModifierKeys.Control)
            {
                OpenCommand.Execute(null);
            }
            else if (key == Key.I && modifiers == ModifierKeys.Control)
            {
                FocusListAndSelectFirst();
            }
        }
    }
}
