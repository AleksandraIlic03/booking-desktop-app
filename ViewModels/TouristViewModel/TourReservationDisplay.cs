using System;
namespace BookingApp.ViewModels.TouristViewModel
{
    public class TourReservationDisplay
    {
        public int ExecutionId { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public TimeSpan Length { get; set; }
        public DateTime Date { get; set; }

        public string Time {  get; set; }
        // Add other properties as needed

        public TourReservationDisplay()
        {
            ExecutionId = 0;
            Name = string.Empty;
            Location = string.Empty;
            Length = TimeSpan.Zero;
            Date = DateTime.MinValue;
            Time = string.Empty;
        }

        /*public TourReservationDisplay(string name, string location, string length, DateTime date)
        {
            Name = name;
            Location = location;
            Length = length;
            Date = date;
        }*/
    }
}