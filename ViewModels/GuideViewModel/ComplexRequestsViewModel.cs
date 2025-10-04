using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.DTO.GuideDTO;
using BookingApp.DTO.TouristDTO;
using BookingApp.Model.TouristModel;
using BookingApp.Repository.TouristRepository;
using BookingApp.Service.GuideService;
using BookingApp.Utill;
using BookingApp.View;

namespace BookingApp.ViewModels.GuideViewModel
{
    public class ComplexRequestsViewModel : INotifyPropertyChanged
    {
        private ComplexTourRequestDTO _selectedComplexRequest;

        private readonly ComplexTourRequestRepository _requestRepository;
        private readonly ComplexRequestPartRepository _partRepository;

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
            _requestRepository = new ComplexTourRequestRepository();
            _partRepository = new ComplexRequestPartRepository();
            var pendingRequests = _requestRepository.GetByStatus(
                Model.TouristModel.TourRequestStatus.Pending
            );

            ComplexRequests = new ObservableCollection<ComplexTourRequestDTO>(
                pendingRequests
                    .Select(r => ComplexTourRequestDTO.FromModel(r))
                    .OrderBy(r => r.CreatedAt)
            );

            OpenCommand = new RelayCommand<object>(
                _ => OpenSelectedRequest(),
                _ => SelectedComplexRequest != null
            );
        }

        private void OpenSelectedRequest()
        {
            if (SelectedComplexRequest != null)
            {
                var subrequests = SelectedComplexRequest
                    .PartIds.Select(id => _partRepository.GetById(id))
                    .Where(sr => sr != null)
                    .ToList();

                var subrequestDtos = new ObservableCollection<ComplexRequestPartDTO>(
                    subrequests.Select(ComplexRequestPartDTO.FromModel)
                );
                var complexRequestPartPage = new ComplexRequestPartView(subrequestDtos);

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
