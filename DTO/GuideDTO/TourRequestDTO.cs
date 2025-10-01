using BookingApp.DTO.OwnerDTO;
using BookingApp.Model.GuideModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.DTO.GuideDTO
{
    public enum TourRequestStatus
    {
        Pending,
        Accepted
    }
    public class TourRequestDTO : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private int _id;
        private LocationDTO _location;
        private string _description;
        private CultureInfo _language;
        private int _capacity;
        private DateTime? _startDateRange;
        private DateTime? _endDateRange;
        private TourRequestStatus _status;

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public LocationDTO Location
        {
            get => _location;
            set { _location = value; OnPropertyChanged(); }
        }

        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

        public CultureInfo Language
        {
            get => _language;
            set { _language = value; OnPropertyChanged(); }
        }

        public int Capacity
        {
            get => _capacity;
            set { _capacity = value; OnPropertyChanged(); }
        }

        public DateTime? StartDateRange
        {
            get => _startDateRange;
            set { _startDateRange = value; OnPropertyChanged(); }
        }
        public DateTime? EndDateRange
        {
            get => _endDateRange;
            set { _endDateRange = value; OnPropertyChanged(); }
        }

        public TourRequestStatus Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }
        public TourRequestDTO(int id, LocationDTO location, string description, CultureInfo language,
                      int capacity, DateTime? startDateRange, DateTime? endDateRange)
        {
            Id = id;
            Location = location;
            Description = description;
            Language = language;
            Capacity = capacity;
            StartDateRange = startDateRange;
            EndDateRange = endDateRange;
            Status = TourRequestStatus.Pending;
        }

        public string DateRangeDisplay
        {
            get
            {
                string start = StartDateRange?.ToString("dd.MM.yyyy") ?? "?";
                string end = EndDateRange?.ToString("dd.MM.yyyy") ?? "?";
                return $"{start} - {end}";
            }
        }

        public static ObservableCollection<TourRequestDTO> CreateMockList()
        {
            return new ObservableCollection<TourRequestDTO>
            {
                new TourRequestDTO(
                    1,
                    new LocationDTO { City = "Beograd", Country = "Srbija" },
                    "Obilazak Kalemegdana i Knez Mihailove ulice",
                    new CultureInfo("sr-RS"),
                    20,
                    DateTime.Now.AddDays(-50),
                    DateTime.Now.AddDays(-45)
                ),
                new TourRequestDTO(
                    2,
                    new LocationDTO { City = "Pariz", Country = "Francuska" },
                    "Poseta Ajfelovom tornju i Luvru",
                    new CultureInfo("fr-FR"),
                    15,
                    DateTime.Now.AddDays(-120),
                    DateTime.Now.AddDays(-115)
                ),
                new TourRequestDTO(
                    3,
                    new LocationDTO { City = "Rim", Country = "Italija" },
                    "Obilazak Koloseuma i rimskog foruma",
                    new CultureInfo("it-IT"),
                    25,
                    DateTime.Now.AddDays(-200),
                    DateTime.Now.AddDays(-193)
                ),
                new TourRequestDTO(
                    4,
                    new LocationDTO { City = "Berlin", Country = "Nemačka" },
                    "Obilazak Brandenburške kapije i Berlinskog zida",
                    new CultureInfo("de-DE"),
                    30,
                    DateTime.Now.AddDays(-10),
                    DateTime.Now.AddDays(-5)
                ),
                new TourRequestDTO(
                    5,
                    new LocationDTO { City = "London", Country = "Velika Britanija" },
                    "Poseta Big Benu i London Eye-u",
                    new CultureInfo("en-GB"),
                    18,
                    DateTime.Now.AddDays(-90),
                    DateTime.Now.AddDays(-85)
                )
            };
        }

        public static ObservableCollection<TourRequestDTO> CreateLargeMockList()
        {
            return new ObservableCollection<TourRequestDTO>
            {
                new TourRequestDTO(
                    1,
                    new LocationDTO { City = "Beograd", Country = "Srbija" },
                    "Obilazak Kalemegdana i Knez Mihailove ulice",
                    new CultureInfo("sr-RS"),
                    20,
                    DateTime.Now.AddDays(-50),
                    DateTime.Now.AddDays(-45)
                ),
                new TourRequestDTO(
                    2,
                    new LocationDTO { City = "Pariz", Country = "Francuska" },
                    "Poseta Ajfelovom tornju i Luvru",
                    new CultureInfo("fr-FR"),
                    15,
                    DateTime.Now.AddDays(-120),
                    DateTime.Now.AddDays(-115)
                ),
                new TourRequestDTO(
                    3,
                    new LocationDTO { City = "Rim", Country = "Italija" },
                    "Obilazak Koloseuma i rimskog foruma",
                    new CultureInfo("it-IT"),
                    25,
                    DateTime.Now.AddDays(-200),
                    DateTime.Now.AddDays(-193)
                ),
                new TourRequestDTO(
                    4,
                    new LocationDTO { City = "Berlin", Country = "Nemačka" },
                    "Obilazak Brandenburške kapije i Berlinskog zida",
                    new CultureInfo("de-DE"),
                    30,
                    DateTime.Now.AddDays(-10),
                    DateTime.Now.AddDays(-5)
                ),
                new TourRequestDTO(
                    5,
                    new LocationDTO { City = "London", Country = "Velika Britanija" },
                    "Poseta Big Benu i London Eye-u",
                    new CultureInfo("en-GB"),
                    18,
                    DateTime.Now.AddDays(-90),
                    DateTime.Now.AddDays(-85)
                ),
                new TourRequestDTO(
                    6,
                    new LocationDTO { City = "Madrid", Country = "Španija" },
                    "Obilazak kraljevske palate i Prado muzeja",
                    new CultureInfo("es-ES"),
                    22,
                    DateTime.Now.AddDays(-15),
                    DateTime.Now.AddDays(-10)
                ),
                new TourRequestDTO(
                    7,
                    new LocationDTO { City = "Atina", Country = "Grčka" },
                    "Akropolj i Partenon",
                    new CultureInfo("el-GR"),
                    28,
                    DateTime.Now.AddDays(-60),
                    DateTime.Now.AddDays(-55)
                ),
                new TourRequestDTO(
                    8,
                    new LocationDTO { City = "Amsterdam", Country = "Holandija" },
                    "Vožnja kanalima i poseta muzeju Van Goga",
                    new CultureInfo("nl-NL"),
                    26,
                    DateTime.Now.AddDays(-30),
                    DateTime.Now.AddDays(-25)
                ),
                new TourRequestDTO(
                    9,
                    new LocationDTO { City = "Beograd", Country = "Srbija" },
                    "Noćni život u Skadarliji",
                    new CultureInfo("sr-RS"),
                    35,
                    DateTime.Now.AddDays(-5),
                    DateTime.Now.AddDays(0)
                ),
                new TourRequestDTO(
                    10,
                    new LocationDTO { City = "Pariz", Country = "Francuska" },
                    "Šetnja Monmartrom i poseta Bazilici Sacré-Cœur",
                    new CultureInfo("fr-FR"),
                    12,
                    DateTime.Now.AddDays(-250),
                    DateTime.Now.AddDays(-245)
                ),
                new TourRequestDTO(
                    11,
                    new LocationDTO { City = "Berlin", Country = "Nemačka" },
                    "Moderni Berlin i Checkpoint Charlie",
                    new CultureInfo("de-DE"),
                    20,
                    DateTime.Now.AddDays(-40),
                    DateTime.Now.AddDays(-35)
                ),
                new TourRequestDTO(
                    12,
                    new LocationDTO { City = "London", Country = "Velika Britanija" },
                    "Tura po muzeju Madame Tussauds",
                    new CultureInfo("en-GB"),
                    16,
                    DateTime.Now.AddDays(-70),
                    DateTime.Now.AddDays(-65)
                ),
                new TourRequestDTO(
                    13,
                    new LocationDTO { City = "Rim", Country = "Italija" },
                    "Fontana di Trevi i Panteon",
                    new CultureInfo("it-IT"),
                    28,
                    DateTime.Now.AddDays(-150),
                    DateTime.Now.AddDays(-145)
                ),
                new TourRequestDTO(
                    14,
                    new LocationDTO { City = "Madrid", Country = "Španija" },
                    "Fudbalski stadion Santiago Bernabeu",
                    new CultureInfo("es-ES"),
                    22,
                    DateTime.Now.AddDays(-12),
                    DateTime.Now.AddDays(-7)
                ),
                new TourRequestDTO(
                    15,
                    new LocationDTO { City = "Atina", Country = "Grčka" },
                    "Nacionalni arheološki muzej",
                    new CultureInfo("el-GR"),
                    24,
                    DateTime.Now.AddDays(-180),
                    DateTime.Now.AddDays(-175)
                ),
                new TourRequestDTO(
                    16,
                    new LocationDTO { City = "Amsterdam", Country = "Holandija" },
                    "Kuća Ane Frank",
                    new CultureInfo("nl-NL"),
                    30,
                    DateTime.Now.AddDays(-25),
                    DateTime.Now.AddDays(-20)
                ),
                new TourRequestDTO(
                    17,
                    new LocationDTO { City = "Beograd", Country = "Srbija" },
                    "Ada Ciganlija – jezero i plaža",
                    new CultureInfo("sr-RS"),
                    40,
                    DateTime.Now.AddDays(-3),
                    DateTime.Now.AddDays(2)
                ),
                new TourRequestDTO(
                    18,
                    new LocationDTO { City = "London", Country = "Velika Britanija" },
                    "Westminster Abbey i Tower Bridge",
                    new CultureInfo("en-GB"),
                    19,
                    DateTime.Now.AddDays(-95),
                    DateTime.Now.AddDays(-90)
                ),
                new TourRequestDTO(
                    19,
                    new LocationDTO { City = "Pariz", Country = "Francuska" },
                    "Versaj palača",
                    new CultureInfo("fr-FR"),
                    14,
                    DateTime.Now.AddDays(-210),
                    DateTime.Now.AddDays(-205)
                ),
                new TourRequestDTO(
                    20,
                    new LocationDTO { City = "Berlin", Country = "Nemačka" },
                    "Muzejski ostrvo",
                    new CultureInfo("de-DE"),
                    27,
                    DateTime.Now.AddDays(-55),
                    DateTime.Now.AddDays(-50)
                )
            };
        }
        public TourRequestDTO() { Status = TourRequestStatus.Pending; }
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
