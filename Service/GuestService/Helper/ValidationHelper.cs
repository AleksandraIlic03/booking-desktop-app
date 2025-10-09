using BookingApp.DTO.GuestDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Service.GuestService.Helper
{
    public static class ValidationHelper
    {
        public static (bool IsValid, string ErrorMessage) ValidateSearchParameters(SearchParametersDTO parameters)
        {
            var errorMessage = GetValidationError(parameters);
            return string.IsNullOrEmpty(errorMessage)
                ? (true, string.Empty)
                : (false, errorMessage);
        }

        private static string GetValidationError(SearchParametersDTO parameters)
        {
            if (IsInvalidGuests(parameters.Guests))
                return "Please enter the number of guests.";

            if (IsInvalidDays(parameters.Days))
                return "Please enter the number of nights.";

            return GetDateRangeError(parameters);
        }

        private static bool IsInvalidGuests(int guests) => guests <= 0;

        private static bool IsInvalidDays(int days) => days <= 0;

        private static string GetDateRangeError(SearchParametersDTO parameters)
        {
            if (AreDatesNotSet(parameters))
                return string.Empty;

            if (IsStartDateAfterEndDate(parameters))
                return "Start date cannot be after end date.";

            if (IsStayLongerThanRange(parameters))
                return "Number of nights cannot exceed the selected date range.";

            return string.Empty;
        }

        private static bool AreDatesNotSet(SearchParametersDTO p)
            => p.StartDate == default || p.EndDate == default;

        private static bool IsStartDateAfterEndDate(SearchParametersDTO p)
            => p.StartDate > p.EndDate;

        private static bool IsStayLongerThanRange(SearchParametersDTO p)
            => (p.EndDate - p.StartDate).Days < p.Days;

        public static bool ValidateReview(OwnerReviewDTO review, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (review.CleanlinessRating == 0)
            {
                errorMessage = "Please rate Cleanliness and HostBehavior";
                return false;
            }

            if (review.HostBehaviorRating == 0)
            {
                errorMessage = "Please rate Cleanliness and HostBehavior";
                return false;
            }

            return true;
        }
    }
}
