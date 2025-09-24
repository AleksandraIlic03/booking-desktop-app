using BookingApp.DTO.GuideDTO;
using BookingApp.Model;

namespace BookingApp.Service.GuideService
{
    public static class GuideSession
    {
        public static UserDTO LoggedInUser { get; set; }
        public static TourExecutionDTO CurrentActiveExecution { get; set; }
    }
}
