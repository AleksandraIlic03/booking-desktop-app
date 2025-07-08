using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Linq;

namespace BookingApp.Model
{
    public class Guide : ISerializable
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public Guide() { }
        public Guide(int userId) => UserId = userId;
        public string[] ToCSV()
        {
            string[] csvValues =
                {
                    Id.ToString(),
                    UserId.ToString()
                };
            return csvValues;
        }
        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            UserId = Convert.ToInt32(values[1]);
        }
    }
}
