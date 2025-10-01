using BookingApp.DTO.GuideDTO;
using System;
using System.Collections.Generic;

namespace BookingApp.Service
{
    public class TourValidationService
    {
        private readonly Dictionary<string, string> _validationErrors = new();
        public event Action<string, string> ValidationErrorOccurred;

        public void ValidateField(string fieldName, bool hasError, string errorMessage)
        {
            if (hasError)
            {
                _validationErrors[fieldName] = errorMessage;
                ValidationErrorOccurred?.Invoke(fieldName, errorMessage);
            }
            else
            {
                _validationErrors.Remove(fieldName);
                ValidationErrorOccurred?.Invoke(fieldName, null);
            }
        }

        public void ValidateTourName(string name)
        {
            ValidateField("TourName",
                string.IsNullOrWhiteSpace(name),
                "Tour name is required");
        }

        public void ValidateLocation(string city, string country)
        {
            ValidateField("City",
                string.IsNullOrWhiteSpace(city),
                "City is required");

            ValidateField("Country",
                string.IsNullOrWhiteSpace(country),
                "Country is required");
        }

        public void ValidateCapacity(int capacity)
        {
            ValidateField("Capacity",
                capacity <= 0,
                "Capacity must be greater than 0");
        }

        public void ValidateDuration(int hours, int minutes)
        {
            ValidateField("DurationHours",
                hours < 0,
                "Duration hours must be valid");

            ValidateField("DurationMinutes",
                minutes < 0 || minutes >= 60,
                "Duration minutes must be between 0 and 59");

            ValidateField("DurationTotal",
                hours == 0 && minutes == 0,
                "Duration cannot be 00:00");
        }

        public void ValidateKeyPoints(int keyPointsCount)
        {
            ValidateField("KeyPoints",
                keyPointsCount < 2,
                "There must be at least two key points (start and finish)");
        }

        public void ValidateStartTimes(int startTimesCount)
        {
            ValidateField("StartTimes",
                startTimesCount < 1,
                "There must be at least one start time");
        }

        public bool ValidateAllFields(TourDTO tour)
        {
            ValidateTourName(tour.Name);

            ValidateLocation(
                tour.Location?.City,
                tour.Location?.Country);

            ValidateCapacity(tour.Capacity);

            ValidateDuration(
                tour.Duration.Hours,
                tour.Duration.Minutes);

            ValidateKeyPoints(tour.KeyPoints?.Count ?? 0);
            ValidateStartTimes(tour.StartTimes?.Count ?? 0);

            return !HasErrors;
        }

        public void ValidateProperty(TourDTO tour, string propertyName)
        {
            switch (propertyName)
            {
                case nameof(TourDTO.Name):
                    ValidateTourName(tour.Name);
                    break;
                case nameof(TourDTO.Location):
                    ValidateLocation(tour.Location?.City, tour.Location?.Country);
                    break;
                case nameof(TourDTO.Capacity):
                    ValidateCapacity(tour.Capacity);
                    break;
                case nameof(TourDTO.Duration):
                    ValidateDuration(tour.Duration.Hours, tour.Duration.Minutes);
                    break;
                case "City":
                case "Country":
                    ValidateLocation(tour.Location?.City, tour.Location?.Country);
                    break;
            }
        }

        public bool HasErrors => _validationErrors.Count > 0;

        public void ClearAllErrors()
        {
            var errorFields = new List<string>(_validationErrors.Keys);
            _validationErrors.Clear();

            foreach (var field in errorFields)
            {
                ValidationErrorOccurred?.Invoke(field, null);
            }
        }
    }
}