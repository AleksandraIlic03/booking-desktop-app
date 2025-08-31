using BookingApp.Model.TouristModel;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository.TouristRepository
{
    public class SpecialTourRequestRepository
    {
        private const string FilePath = "../../../Resources/Data/tour_special_requests.csv";

        private readonly Serializer<SpecialTourRequest> _serializer;

        private List<SpecialTourRequest> _special_requests;
        public SpecialTourRequestRepository() {
            _serializer = new Serializer<SpecialTourRequest>();
            _special_requests = _serializer.FromCSV(FilePath);
        }

        public List<SpecialTourRequest> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public SpecialTourRequest Save(SpecialTourRequest reservation)
        {
            reservation.Id = NextId();
            _special_requests = _serializer.FromCSV(FilePath);
            _special_requests.Add(reservation);
            _serializer.ToCSV(FilePath, _special_requests);
            return reservation;
        }

        public void Update(SpecialTourRequest reservation)
        {
            _special_requests = _serializer.FromCSV(FilePath);
            for (int i = 0; i < _special_requests.Count; i++)
            {
                if (_special_requests[i].Id == reservation.Id)
                {
                    _special_requests[i] = reservation;
                    break;
                }
            }
            _serializer.ToCSV(FilePath, _special_requests);
        }

        public int NextId()
        {
            _special_requests = _serializer.FromCSV(FilePath);
            if (_special_requests.Count < 1)
            {
                return 1;
            }
            return _special_requests.Max(c => c.Id) + 1;
        }

        public List<SpecialTourRequest> GetByStatus(RequestStatus status)
        {
            return _special_requests.Where(r => r.Status == status).ToList();
        }
    }
}
