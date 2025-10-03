using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository
{
    public class LocationRepository
    {
        private const string FilePath = "../../../Resources/Data/locations.csv";

        private readonly Serializer<Location> _serializer;
        private List<Location> _locations;

        public LocationRepository()
        {
            _serializer = new Serializer<Location>();
            _locations = _serializer.FromCSV(FilePath);
        }

        public Location Save(Location location)
        {
            location.Id = NextId();
            _locations = _serializer.FromCSV(FilePath);
            _locations.Add(location);
            _serializer.ToCSV(FilePath, _locations);
            return location;
        }
        public Location GetById(int id)
        {
            _locations = _serializer.FromCSV(FilePath);
            return _locations.FirstOrDefault(a => a.Id == id);
        }
        public List<Location> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }
        public int NextId()
        {
            _locations = _serializer.FromCSV(FilePath);
            if (_locations.Count == 0)
                return 1;

            return _locations.Max(l => l.Id) + 1;
        }

        public void Delete(Location location)
        {
            _locations = _serializer.FromCSV(FilePath);
            _locations.RemoveAll(l => l.Id == location.Id);
            _serializer.ToCSV(FilePath, _locations);
        }

        public Location GetByCityAndCountry(string city, string country)
        {
            _locations = _serializer.FromCSV(FilePath);
            return _locations.FirstOrDefault(l => l.City == city && l.Country == country);
        }

        public void DeleteIfUnused(Location locationToDelete)
        {
            var accommodationRepository = new AccommodationRepository();
            var allAccommodations = accommodationRepository.GetAll();

            bool isUsed = allAccommodations.Any(a => a.Location != null && a.Location.Id == locationToDelete.Id);

            if (!isUsed)
            {
                Delete(locationToDelete);
            }
        }

        public Location GetFullLocationById(int id)
        {
            _locations = _serializer.FromCSV(FilePath); 
            return _locations.FirstOrDefault(l => l.Id == id);
        }


    }
}
