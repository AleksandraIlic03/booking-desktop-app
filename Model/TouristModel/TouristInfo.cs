using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Xml.Linq;

namespace BookingApp.Model.TouristModel
{
    public class TouristInfo
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string Age { get; set; }


        public TouristInfo(string firstName, string lastName, string phoneNumber, string age)
        {
            FirstName = firstName;
            LastName = lastName;
            PhoneNumber = phoneNumber;
            Age = age;
        }

        public string ToCSV() => $"{Id}^{FirstName}^{LastName}^{PhoneNumber}^{Age}";

        public static TouristInfo FromCSV(string s)
        {
            var parts = s.Split('^');
            return new TouristInfo(parts[1], parts[2], parts[3], parts[4]) { Id = Convert.ToInt32(parts[0]) };
        }

        public override string ToString()
        {
            return $"{FirstName} {LastName}, Phone: {PhoneNumber}, Age: {Age}";
        }
    }
}
