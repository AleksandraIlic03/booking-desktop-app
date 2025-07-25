using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;

namespace BookingApp.Model.OwnerModel
{
    public class AccommodationType : ISerializable
    {
        public int Id { get; set; }
        public string Name { get; set; }  // "apartman", "kuća", "koliba"

        public AccommodationType() { }

        public AccommodationType(string name)
        {
            Name = name;
        }

        public string[] ToCSV()
        {
            string[] csvValues = {
                Id.ToString(),
                Name
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            Name = values[1];
        }

        public override bool Equals(object obj)
        {
            return obj is AccommodationType other && Name == other.Name;
        }
        public override int GetHashCode() => Name.GetHashCode();

    }
}
