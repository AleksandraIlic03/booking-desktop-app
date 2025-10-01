using BookingApp.DTO.OwnerDTO;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BookingApp.DTO.GuideDTO
{
    public class ComplexTourRequestDTO : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private int _id;
        private string _name;
        private string _description;
        private ObservableCollection<TourRequestDTO> _subRequests;

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

        public ObservableCollection<TourRequestDTO> SubRequests
        {
            get => _subRequests;
            set { _subRequests = value; OnPropertyChanged(); }
        }

        public ComplexTourRequestDTO()
        {
            SubRequests = new ObservableCollection<TourRequestDTO>();
        }

        public ComplexTourRequestDTO(int id, string name, string description, ObservableCollection<TourRequestDTO> subRequests)
        {
            Id = id;
            Name = name;
            Description = description;
            SubRequests = subRequests ?? new ObservableCollection<TourRequestDTO>();
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public static ObservableCollection<ComplexTourRequestDTO> CreateMockList()
        {
            var allTourRequests = TourRequestDTO.CreateMockList();

            var complexList = new ObservableCollection<ComplexTourRequestDTO>();

            for (int i = 1; i <= 5; i++)
            {
                var subRequests = new ObservableCollection<TourRequestDTO>();

                int count = i + 1;
                for (int j = 0; j < count && j < allTourRequests.Count; j++)
                {
                    subRequests.Add(allTourRequests[j]);
                }

                complexList.Add(new ComplexTourRequestDTO
                {
                    Id = i,
                    Name = $"Složena tura {i}",
                    Description = $"Ovo je opis složene ture {i}. Sadrži {count} podzahtjeva.",
                    SubRequests = subRequests
                });
            }

            return complexList;
        }
    }
}
