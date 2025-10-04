using BookingApp.Model.GuestModel;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BookingApp.Repository.GuestRepository
{
    public class RestrictionRepository 
    {
        private const string FilePath = "../../../Resources/Data/restrictions.csv";
        private readonly Serializer<Restriction> _serializer;
        private List<Restriction> _restrictions;

        public RestrictionRepository()
        {
            _serializer = new Serializer<Restriction>();
            _restrictions = File.Exists(FilePath)
                ? _serializer.FromCSV(FilePath)
                : new List<Restriction>();
        }

        public List<Restriction> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public void Add(Restriction restriction)
        {
            restriction.Id = NextId();
            _restrictions.Add(restriction);
            Save();
        }

        public void Save()
        {
            _serializer.ToCSV(FilePath, _restrictions);
        }

        public int NextId()
        {
            return _restrictions.Count == 0 ? 1 : _restrictions.Max(r => r.Id) + 1;
        }

        public void Delete(Restriction restriction)
        {
            _restrictions.Remove(restriction);
            Save();
        }

        public void Update(Restriction restriction)
        {
            var existing = _restrictions.FirstOrDefault(r => r.Id == restriction.Id);
            if (existing != null)
            {
                _restrictions.Remove(existing);
                _restrictions.Add(restriction);
                Save();
            }
        }

        public Restriction GetById(int id)
        {
            return _restrictions.FirstOrDefault(r => r.Id == id);
        }

    }
}
