using BookingApp.DTO.OwnerDTO;
using BookingApp.Model.TouristModel;
using HarfBuzzSharp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BookingApp.DTO.TouristDTO
{
    public class ComplexTourRequestDTO : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private int _id;
        private string _title;
        private DateTime _createdAt;
        private TourRequestStatus _status;
        private ObservableCollection<TouristInfoDTO> _tourists;
        private ObservableCollection<int> _partIds;
        private string _description;

        public int Id
        {
            get => _id;
            set
            {
                _id = value;
                OnPropertyChanged();
            }
        }
        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                OnPropertyChanged();
            }
        }
        public DateTime CreatedAt
        {
            get => _createdAt;
            set
            {
                _createdAt = value;
                OnPropertyChanged();
            }
        }
        public TourRequestStatus Status
        {
            get => _status;
            set
            {
                _status = value;
                OnPropertyChanged();
            }
        }
        public ObservableCollection<TouristInfoDTO> Tourists
        {
            get => _tourists;
            set
            {
                _tourists = value;
                OnPropertyChanged();
            }
        }
        public ObservableCollection<int> PartIds
        {
            get => _partIds;
            set
            {
                _partIds = value;
                OnPropertyChanged();
            }
        }
        public string Description
        {
            get => _description;
            set
            {
                _description = value;
                OnPropertyChanged();
            }
        }
        public ComplexTourRequestDTO() { }

        public ComplexTourRequestDTO(
            int id,
            string title,
            DateTime createdAt,
            TourRequestStatus status,
            ObservableCollection<TouristInfoDTO> tourists,
            ObservableCollection<int> partIds,
            string description
        )
        {
            Id = id;
            Title = title;
            CreatedAt = createdAt;
            Status = status;
            Tourists = tourists ?? new ObservableCollection<TouristInfoDTO>();
            PartIds = partIds ?? new ObservableCollection<int>();
            Description = description;
        }

        public static ComplexTourRequestDTO FromModel(ComplexTourRequest model)
        {
            return new ComplexTourRequestDTO
            {
                Id = model.Id,
                Title = model.Title,
                CreatedAt = model.CreatedAt,
                Status = model.Status,
                Tourists = new ObservableCollection<TouristInfoDTO>(
                    model.Tourists.Select(t => new TouristInfoDTO(t))),
                PartIds = new ObservableCollection<int>(model.PartIds),
                Description = model.Description
            };
        }

        public ComplexTourRequest ToModel()
        {
            return new ComplexTourRequest
            {
                Id = this.Id,
                Title = this.Title,
                CreatedAt = this.CreatedAt,
                Status = this.Status,
                Tourists = this.Tourists.Select(t => t.ToModel()).ToList(),
                PartIds = this.PartIds.ToList(),
                Description = this.Description
            };
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
