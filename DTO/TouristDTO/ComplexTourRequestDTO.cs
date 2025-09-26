using BookingApp.DTO.TouristDTO;
using System;
using System.Collections.Generic;

namespace BookingApp.Model.DTO
{
    public class ComplexTourRequestDTO
    {
        public int Id { get; set; }
        public int TouristId { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<SpecialTourRequestDTO> Parts { get; set; } = new List<SpecialTourRequestDTO>();
    }
}
