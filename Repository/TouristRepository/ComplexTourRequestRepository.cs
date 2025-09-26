using BookingApp.Model.TouristModel;
using BookingApp.Serializer;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Repository.TouristRepository
{
    public class ComplexTourRequestRepository
    {
        private readonly Serializer<ComplexTourRequest> _serializer;
        private readonly string _filePath = "../../../Resources/Data/complexTourRequests.csv";

        private List<ComplexTourRequest> _requests;

        public ComplexTourRequestRepository()
        {
            _serializer = new Serializer<ComplexTourRequest>();
            _requests = _serializer.FromCSV(_filePath);
        }

        public List<ComplexTourRequest> GetAll()
        {
            return _requests;
        }

        public ComplexTourRequest GetById(int id)
        {
            return _requests.FirstOrDefault(r => r.Id == id);
        }

        public ComplexTourRequest Save(ComplexTourRequest request)
        {
            request.Id = _requests.Count > 0 ? _requests.Max(r => r.Id) + 1 : 1;
            _requests.Add(request);
            _serializer.ToCSV(_filePath, _requests);
            return request;
        }

        public void Update(ComplexTourRequest request)
        {
            var existing = GetById(request.Id);
            if (existing != null)
            {
                int index = _requests.IndexOf(existing);
                _requests[index] = request;
                _serializer.ToCSV(_filePath, _requests);
            }
        }

        public void Delete(ComplexTourRequest request)
        {
            _requests.Remove(request);
            _serializer.ToCSV(_filePath, _requests);
        }
    }
}
