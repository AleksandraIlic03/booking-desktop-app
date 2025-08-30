using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace BookingApp.ViewModel
{
    public class ValidationService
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
        public void ValidateBasicInfo(TourBasicInfo basicInfo, string propertyName)
        {
            switch (propertyName)
            {
                case nameof(TourBasicInfo.TourName):
                    ValidateField(nameof(TourBasicInfo.TourName),
                        string.IsNullOrWhiteSpace(basicInfo.TourName),
                        "Tour name is required");
                    break;
                case nameof(TourBasicInfo.City):
                    ValidateField(nameof(TourBasicInfo.City),
                        string.IsNullOrWhiteSpace(basicInfo.City),
                        "City is required");
                    break;
                case nameof(TourBasicInfo.Country):
                    ValidateField(nameof(TourBasicInfo.Country),
                        string.IsNullOrWhiteSpace(basicInfo.Country),
                        "Country is required");
                    break;
                case nameof(TourBasicInfo.Capacity):
                    ValidateField(nameof(TourBasicInfo.Capacity),
                        string.IsNullOrWhiteSpace(basicInfo.Capacity) || !int.TryParse(basicInfo.Capacity, out _),
                        "Tour capacity is required and must be a number");
                    break;
            }
        }

        public void ValidateDuration(TourDuration duration, string propertyName)
        {
            switch (propertyName)
            {
                case nameof(TourDuration.DurationHours):
                    ValidateField(nameof(TourDuration.DurationHours),
                        string.IsNullOrWhiteSpace(duration.DurationHours) || !int.TryParse(duration.DurationHours, out _),
                        "Tour duration (hours) is required and must be a number");
                    break;
                case nameof(TourDuration.DurationMinutes):
                    ValidateField(nameof(TourDuration.DurationMinutes),
                        string.IsNullOrWhiteSpace(duration.DurationMinutes) || !int.TryParse(duration.DurationMinutes, out _),
                        "Tour duration (minutes) is required and must be a number");
                    break;
            }
        }

        public bool ValidateAll(TourBasicInfo basicInfo, TourDuration duration,
            KeyPointsManager keyPointsManager, StartTimesManager startTimesManager)
        {
            ValidateBasicInfo(basicInfo, nameof(TourBasicInfo.TourName));
            ValidateBasicInfo(basicInfo, nameof(TourBasicInfo.City));
            ValidateBasicInfo(basicInfo, nameof(TourBasicInfo.Country));
            ValidateBasicInfo(basicInfo, nameof(TourBasicInfo.Capacity));

            ValidateDuration(duration, nameof(TourDuration.DurationHours));
            ValidateDuration(duration, nameof(TourDuration.DurationMinutes));

            ValidateField(nameof(KeyPointsManager.KeyPoints),
                keyPointsManager.KeyPoints.Count < 2,
                "There must be at least two key points (start and finish)");

            ValidateField(nameof(StartTimesManager.StartTimes),
                startTimesManager.StartTimes.Count < 1,
                "There must be at least one start time of the tour");

            return !HasErrors;
        }

        public bool HasErrors => _validationErrors.Count > 0;
    }
}