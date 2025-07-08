using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Model;
using BookingApp.Serializer;

namespace BookingApp.Repository
{
    public class GuideRepository
    {
        private const string FilePath = "../../../Resources/Data/guides.csv";

        private readonly Serializer<Guide> _serializer;
        
        private List<Guide> _guides;

        public GuideRepository()
        {
            _serializer = new Serializer<Guide>();
            _guides = _serializer.FromCSV(FilePath);
        }

        public Guide GetByUser(User user)
        {
            _guides = _serializer.FromCSV(FilePath);
            return _guides.FirstOrDefault(g => g.UserId == user.Id);
        }

        public List<Guide> GetAll() => _serializer.FromCSV(FilePath);
    }
}
