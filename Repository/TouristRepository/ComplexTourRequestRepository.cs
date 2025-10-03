using BookingApp.Model.GuideModel;
using BookingApp.Model.TouristModel;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository.TouristRepository
{
    public class ComplexTourRequestRepository
    {
        private const string FilePath = "../../../Resources/Data/complex_tour_requests.csv";

        private readonly Serializer<ComplexTourRequest> _serializer;

        private List<ComplexTourRequest> _requests;

        public ComplexTourRequestRepository()
        {
            _serializer = new Serializer<ComplexTourRequest>();
            _requests = _serializer.FromCSV(FilePath);
        }

        public List<ComplexTourRequest> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public ComplexTourRequest Save(ComplexTourRequest request)
        {
            request.Id = NextId();
            _requests = _serializer.FromCSV(FilePath);
            _requests.Add(request);
            _serializer.ToCSV(FilePath, _requests);
            return request;
        }

        public ComplexTourRequest Update(ComplexTourRequest request)
        {
            _requests = _serializer.FromCSV(FilePath);
            ComplexTourRequest current = _requests.Find(r => r.Id == request.Id);
            int index = _requests.IndexOf(current);
            _requests.Remove(current);
            _requests.Insert(index, request);
            _serializer.ToCSV(FilePath, _requests);
            return request;
        }

        public void Delete(ComplexTourRequest request)
        {
            _requests = _serializer.FromCSV(FilePath);
            ComplexTourRequest found = _requests.Find(r => r.Id == request.Id);
            if (found != null)
            {
                _requests.Remove(found);
                _serializer.ToCSV(FilePath, _requests);
            }
        }

        public int NextId()
        {
            _requests = _serializer.FromCSV(FilePath);
            if (_requests.Count < 1)
            {
                return 1;
            }
            return _requests.Max(c => c.Id) + 1;
        }

        public ComplexTourRequest GetById(int id)
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests.Find(c => c.Id == id) ?? throw new InvalidOperationException($"Complex request with ID {id} not found.");
        }
        public List<ComplexTourRequest> GetByStatus(TourRequestStatus status)
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests.Where(r => r.Status == status).ToList();
        }
    }
}
