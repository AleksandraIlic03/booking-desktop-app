using BookingApp.Model.TouristModel;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository.TouristRepository
{
    public class TourRequestRepository
    {
        private const string FilePath = "../../../Resources/Data/tour_requests.csv";

        private readonly Serializer<TourRequest> _serializer;

        private List<TourRequest> _tour_requests;
        public TourRequestRepository()
        {
            _serializer = new Serializer<TourRequest>();
            _tour_requests = _serializer.FromCSV(FilePath);
        }

        public List<TourRequest> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public TourRequest Save(TourRequest request)
        {
            request.Id = NextId();
            _tour_requests = _serializer.FromCSV(FilePath);
            _tour_requests.Add(request);
            _serializer.ToCSV(FilePath, _tour_requests);
            return request;
        }

        public void Update(TourRequest request)
        {
            _tour_requests = _serializer.FromCSV(FilePath);
            for (int i = 0; i < _tour_requests.Count; i++)
            {
                if (_tour_requests[i].Id == request.Id)
                {
                    _tour_requests[i] = request;
                    break;
                }
            }
            _serializer.ToCSV(FilePath, _tour_requests);
        }

        public int NextId()
        {
            _tour_requests = _serializer.FromCSV(FilePath);
            if (_tour_requests.Count < 1)
            {
                return 1;
            }
            return _tour_requests.Max(c => c.Id) + 1;
        }

        public List<TourRequest> GetByStatus(TourRequestStatus status)
        {
            _tour_requests = _serializer.FromCSV(FilePath);
            return _tour_requests.Where(r => r.Status == status).ToList();
        }
    }
}
