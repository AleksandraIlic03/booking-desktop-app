using BookingApp.Model.TouristModel;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository.TouristRepository
{
    public class ComplexRequestPartRepository
    {
        private const string FilePath = "../../../Resources/Data/complex_request_parts.csv";

        private readonly Serializer<ComplexRequestPart> _serializer;

        private List<ComplexRequestPart> _parts;

        public ComplexRequestPartRepository()
        {
            _serializer = new Serializer<ComplexRequestPart>();
            _parts = _serializer.FromCSV(FilePath);
        }

        public List<ComplexRequestPart> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public ComplexRequestPart Save(ComplexRequestPart part)
        {
            part.Id = NextId();
            _parts = _serializer.FromCSV(FilePath);
            _parts.Add(part);
            _serializer.ToCSV(FilePath, _parts);
            return part;
        }

        public ComplexRequestPart Update(ComplexRequestPart part)
        {
            _parts = _serializer.FromCSV(FilePath);
            ComplexRequestPart current = _parts.Find(r => r.Id == part.Id);
            int index = _parts.IndexOf(current);
            _parts.Remove(current);
            _parts.Insert(index, part);
            _serializer.ToCSV(FilePath, _parts);
            return part;
        }

        public void Delete(ComplexRequestPart part)
        {
            _parts = _serializer.FromCSV(FilePath);
            ComplexRequestPart found = _parts.Find(r => r.Id == part.Id);
            if (found != null)
            {
                _parts.Remove(found);
                _serializer.ToCSV(FilePath, _parts);
            }
        }

        public int NextId()
        {
            _parts = _serializer.FromCSV(FilePath);
            if (_parts.Count < 1)
            {
                return 1;
            }
            return _parts.Max(c => c.Id) + 1;
        }

        public ComplexRequestPart GetById(int id)
        {
            _parts = _serializer.FromCSV(FilePath);
            return _parts.Find(c => c.Id == id) ?? throw new InvalidOperationException($"Complex request with ID {id} not found.");
        }
    }
}
