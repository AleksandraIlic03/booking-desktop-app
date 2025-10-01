using BookingApp.Serializer;
using System;
using System.Drawing;
using BookingApp.Model.OwnerModel;
using Image = BookingApp.Model.OwnerModel.Image;

namespace BookingApp.Model
{
    public class User : ISerializable
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public int? LastViewedAccommodationId { get; set; }
        public Image ProfilePhoto { get; set; }

        public User() { }

        public User(string username, string password, string role)
        {
            Username = username;
            Password = password;
            Role = role;
            LastViewedAccommodationId = null;
        }

        public string[] ToCSV()
        {
            return new string[] { Id.ToString(), Username, Password, Role, LastViewedAccommodationId?.ToString() ?? "null",  ProfilePhoto.Id.ToString()};
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            Username = values[1];
            Password = values[2];
            Role = values[3];
            if (values.Length > 4 && values[4] != "null")
                LastViewedAccommodationId = Convert.ToInt32(values[4]);
            else
                LastViewedAccommodationId = null;
            ProfilePhoto = new Image { Id = int.Parse(values[5]) };
        }
    }
}
