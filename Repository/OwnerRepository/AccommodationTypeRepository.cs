using BookingApp.Model.OwnerModel;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository.OwnerRepository
{
    internal class AccommodationTypeRepository
    {
        private const string FilePath = "../../../Resources/Data/accommodation_types.csv";

        private readonly Serializer<AccommodationType> _serializer;
        private List<AccommodationType> _types;

        public AccommodationTypeRepository()
        {
            _serializer = new Serializer<AccommodationType>();
            _types = _serializer.FromCSV(FilePath);
        }

        public List<AccommodationType> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public AccommodationType Save(AccommodationType type)
        {
            type.Id = NextId();
            _types = _serializer.FromCSV(FilePath);
            _types.Add(type);
            _serializer.ToCSV(FilePath, _types);
            return type;
        }

        public AccommodationType Update(AccommodationType type)
        {
            _types = _serializer.FromCSV(FilePath);
            AccommodationType current = _types.Find(t => t.Id == type.Id);
            int index = _types.IndexOf(current);
            _types.Remove(current);
            _types.Insert(index, type);
            _serializer.ToCSV(FilePath, _types);
            return type;
        }

        public void Delete(AccommodationType type)
        {
            _types = _serializer.FromCSV(FilePath);
            _types.RemoveAll(t => t.Id == type.Id);
            _serializer.ToCSV(FilePath, _types);
        }

        public AccommodationType GetById(int id)
        {
            _types = _serializer.FromCSV(FilePath);
            return _types.FirstOrDefault(t => t.Id == id);
        }

        private int NextId()
        {
            _types = _serializer.FromCSV(FilePath);
            if (_types.Count == 0)
                return 1;
            return _types.Max(t => t.Id) + 1;
        }

        public void DeleteIfUnused(AccommodationType typeToDelete)
        {
            var accommodationRepository = new AccommodationRepository();
            var allAccommodations = accommodationRepository.GetAll();

            bool isUsed = allAccommodations.Any(a => a.Type != null && a.Type.Id == typeToDelete.Id);

            if (!isUsed)
            {
                Delete(typeToDelete);
            }
        }

        public AccommodationType GetOrCreateByName(string name)
        {
            var type = GetAll().FirstOrDefault(t => t.Name == name);
            if (type == null)
            {
                type = new AccommodationType { Name = name };
                type = Save(type);
            }
            return type;
        }

    }
}
