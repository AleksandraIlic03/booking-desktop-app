using BookingApp.DTO.OwnerDTO;
using BookingApp.View;
using BookingApp.ViewModels.OwnerViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using BookingApp.Model;

namespace BookingApp.Service.OwnerService
{
    public class AccommodationRegistrationService
    {
        private readonly RegisterAccommodationViewModel _vm;
        private readonly User _user;
        private readonly MobileHostWindow _hostWindow;

        public AccommodationRegistrationService(RegisterAccommodationViewModel vm, User user, MobileHostWindow hostWindow)
        {
            _vm = vm;
            _user = user;
            _hostWindow = hostWindow;
        }

        public void SubmitAccommodation(string name, string city, string country, int maxGuests, int minDays, int cancelDeadline, string type)
        {
            var dto = new AccommodationDTO
            {
                Name = name,
                City = city,
                Country = country,
                MaxGuests = maxGuests,
                MinDays = minDays,
                CancelDeadline = cancelDeadline,
                Type = new AccommodationTypeDTO { Name = type }
            };

            if (!_vm.Submit(dto, out string error))
            {
                MessageBox.Show(error, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _hostWindow.MainContent.Content = new AccommodationView(_user, _hostWindow);
            MessageBox.Show("Uspešno ste registrovali smeštaj!", "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

}
