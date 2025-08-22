using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BookingApp.Repository.GuideRepository
{
    public class TourExecutionRepository
    {
        private const string FilePath = "../../../Resources/Data/tour_executions.csv";

        private readonly Serializer<TourExecution> _serializer;

        private List<TourExecution> _tour_executions;

        private readonly TourRepository _tourRepository = new TourRepository();

        public TourExecutionRepository()
        {
            _serializer = new Serializer<TourExecution>();
            _tour_executions = _serializer.FromCSV(FilePath);
            foreach (var exec in _tour_executions)
            {
                exec.Tour = _tourRepository.GetById(exec.TourId);
            }
        }

        public List<TourExecution> GetAll()
        {
            _tour_executions = _serializer.FromCSV(FilePath);
            foreach (var exec in _tour_executions)
            {
                exec.Tour = _tourRepository.GetById(exec.TourId);
            }
            return _tour_executions;
        }

        public TourExecution Save(TourExecution tourExecution)
        {
            _tour_executions = GetAll();

            var existing = _tour_executions.FirstOrDefault(e =>
                e.Tour.Id == tourExecution.Tour.Id &&
                e.StartTime == tourExecution.StartTime);

            if (existing != null)
            {
                tourExecution.Id = existing.Id;
                int index = _tour_executions.IndexOf(existing);
                _tour_executions[index] = tourExecution;
            }
            else
            {
                tourExecution.Id = NextId();
                _tour_executions.Add(tourExecution);
            }

            _serializer.ToCSV(FilePath, _tour_executions);
            return tourExecution;
        }

        public int NextId()
        {
            _tour_executions = GetAll();
            if (_tour_executions.Count < 1)
            {
                return 1;
            }
            return _tour_executions.Max(c => c.Id) + 1;
        }

        public bool IsFinished(int tourId, DateTime startTime)
        {
            return GetAll().Any(e => e.Tour.Id == tourId &&
                                        e.StartTime == startTime &&
                                        e.IsFinished);
        }

        public List<TourExecution> GetFinished()
        {
            return GetAll().Where(e => e.IsFinished).ToList();
        }

        public TourExecution GetById(int id)
        {
            _tour_executions = _serializer.FromCSV(FilePath);
            return _tour_executions.Find(c => c.Id == id) ?? throw new InvalidOperationException($"TourExecution with Id {id} not found.");
        }
    }
}
