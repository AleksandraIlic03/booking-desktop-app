using BookingApp.Model.GuestModel;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BookingApp.Repository.GuestRepository
{
    public class ForumRepository
    {
        private const string FilePath = "../../../Resources/Data/forums.csv";
        private readonly Serializer<Forum> _serializer;
        private List<Forum> _forums;

        public ForumRepository()
        {
            _serializer = new Serializer<Forum>();
            _forums = File.Exists(FilePath)
                ? _serializer.FromCSV(FilePath)
                : new List<Forum>();
        }

        public List<Forum> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public void Add(Forum forum)
        {
            forum.Id = NextId();
            _forums.Add(forum);
            Save();
        }

        public void Save()
        {
            _serializer.ToCSV(FilePath, _forums);
        }

        public int NextId()
        {
            return _forums.Count == 0 ? 1 : _forums.Max(r => r.Id) + 1;
        }

        public void Delete(Forum forum)
        {
            _forums.Remove(forum);
            Save();
        }

        public void Update(Forum forum)
        {
            var existing = _forums.FirstOrDefault(r => r.Id == forum.Id);
            if (existing != null)
            {
                _forums.Remove(existing);
                _forums.Add(forum);
                Save();
            }
        }

        public Forum GetById(int id)
        {
            return _forums.FirstOrDefault(r => r.Id == id);
        }
       
    }
}
