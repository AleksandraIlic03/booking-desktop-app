using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;

namespace BookingApp.Model
{
    public class Location : ISerializable
    {

        public int Id { get; set; }
        public string City { get; set; }
        public string Country { get; set; }

        public Location() { }

        public Location(string city, string country)
        {
            City = city;
            Country = country;
        }

        public string[] ToCSV()
        {
            string[] csvValues = {
                Id.ToString(),
                City,
                Country
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            City = values[1];
            Country = values[2];
        }
        public override bool Equals(object obj)
        {
            return obj is Location other &&
                   City == other.City &&
                   Country == other.Country;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(City, Country);
        }
        public override string ToString()
        {
            return $"{City}, {Country}";
        }
    }
}
