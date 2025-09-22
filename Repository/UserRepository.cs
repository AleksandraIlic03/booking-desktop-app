using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Serializer;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Repository
{
    public class UserRepository
    {
        private ImageRepository _imageRepository = new ImageRepository();
        private const string FilePath = "../../../Resources/Data/users.csv";

        private readonly Serializer<User> _serializer;

        private List<User> _users;

        public UserRepository()
        {
            _serializer = new Serializer<User>();
            _users = _serializer.FromCSV(FilePath);
        }

        public User GetByUsername(string username)
        {
            _users = _serializer.FromCSV(FilePath);
            return _users.FirstOrDefault(u => u.Username == username);
        }

        public User GetById(int id)
        {
            _users = _serializer.FromCSV(FilePath);
            return _users.FirstOrDefault(u => u.Id == id);
        }
        public void Update(User user)
        {
            var existing = _users.FirstOrDefault(r => r.Id == user.Id);
            if (existing != null)
            {
                _users.Remove(existing);
                _users.Add(user);
                Save();
            }
        }
        public void Save()
        {
            _serializer.ToCSV(FilePath, _users);
        }


    }
}
