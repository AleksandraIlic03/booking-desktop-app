using BookingApp.Model.OwnerModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository.OwnerRepository
{
    public class AccommodationRepository
    {
        private readonly AccommodationTypeRepository _typeRepository = new AccommodationTypeRepository();
        private readonly LocationRepository _locationRepository = new LocationRepository();
        private readonly ImageRepository _imageRepository = new ImageRepository();

        private const string FilePath = "../../../Resources/Data/accommodations.csv";

        private readonly Serializer<Accommodation> _serializer;
        private List<Accommodation> _accommodations;

        public AccommodationRepository()
        {
            _serializer = new Serializer<Accommodation>();
            _accommodations = _serializer.FromCSV(FilePath);
        }

        public List<Accommodation> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public Accommodation Save(Accommodation accommodation)
        {
            accommodation.Id = NextId();
            _accommodations = _serializer.FromCSV(FilePath);
            _accommodations.Add(accommodation);
            _serializer.ToCSV(FilePath, _accommodations);
            return accommodation;
        }

        public void Update(Accommodation accommodation)
        {
            var existing = _accommodations.FirstOrDefault(r => r.Id == accommodation.Id);
            if (existing != null)
            {
                _accommodations.Remove(existing);
                _accommodations.Add(accommodation);
                _serializer.ToCSV(FilePath, _accommodations);
            }
        }
        public void DeleteById(int id)
        {
            _accommodations = _serializer.FromCSV(FilePath);
            var found = _accommodations.FirstOrDefault(a => a.Id == id);
            if (found != null)
            {
                _accommodations.Remove(found);
                _serializer.ToCSV(FilePath, _accommodations);

                _imageRepository.DeleteByAccommodationId(found.Id);
                _typeRepository.DeleteIfUnused(found.Type);
                _locationRepository.DeleteIfUnused(found.Location);
            }
        }


        public void Delete(Accommodation accommodation)
        {
            _accommodations = _serializer.FromCSV(FilePath);
            Accommodation found = _accommodations.Find(a => a.Id == accommodation.Id);
            if (found != null)
            {
                _accommodations.Remove(found);
                _serializer.ToCSV(FilePath, _accommodations);

                _imageRepository.DeleteByAccommodationId(found.Id);
               
                _typeRepository.DeleteIfUnused(found.Type);
                _locationRepository.DeleteIfUnused(found.Location);
            }
        }

        public Accommodation GetById(int id)
        {
            _accommodations = _serializer.FromCSV(FilePath);
            return _accommodations.FirstOrDefault(a => a.Id == id);
        }

        public List<Accommodation> GetByOwnerId(int ownerId)
        {
            return GetAll().Where(acc => acc.OwnerId == ownerId).ToList();
        }

        private int NextId()
        {
            _accommodations = _serializer.FromCSV(FilePath);
            if (_accommodations.Count == 0)
                return 1;
            return _accommodations.Max(a => a.Id) + 1;
        }

        public string GetAccommodationNameById(string id)
        {
            if (!int.TryParse(id, out int parsedId))
                return "Nepoznato";

            var accommodation = _accommodations.FirstOrDefault(a => a.Id == parsedId);
            return accommodation != null ? accommodation.Name : "Nepoznato";
        }


        public int GetIdByName(string name)
        {
            _accommodations = _serializer.FromCSV(FilePath); 
            var accommodation = _accommodations.FirstOrDefault(a => a.Name == name);
            return accommodation != null ? accommodation.Id : 0;
        }



    }
}
