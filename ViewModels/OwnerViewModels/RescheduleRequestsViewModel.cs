using BookingApp.Model.OwnerModel;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Repository;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using BookingApp.Model.GuestModel;
using BookingApp.Repository.GuestRepository;
using BookingApp.Service.OwnerService;
using BookingApp.DTO.OwnerDTO;

public class RescheduleRequestsViewModel : INotifyPropertyChanged
{
    private readonly RescheduleRequestRepository _requestRepo;
    private readonly UserRepository _userRepo;
    private readonly AccommodationRepository _accommodationRepo;
    private readonly RescheduleReservationService _reservationService;

    public class RescheduleRequestDisplay : INotifyPropertyChanged
    {
        public RescheduleRequestDTO RequestDTO { get; set; }
        public string GuestName { get; set; }
        public string AccommodationName { get; set; }
        public DateTime OldStartDate => RequestDTO?.OldStartDate ?? DateTime.MinValue;
        public DateTime OldEndDate => RequestDTO?.OldEndDate ?? DateTime.MinValue;
        public DateTime NewStartDate => RequestDTO?.NewStartDate ?? DateTime.MinValue;
        public DateTime NewEndDate => RequestDTO?.NewEndDate ?? DateTime.MinValue;

        public string OwnerComment
        {
            get => RequestDTO?.OwnerComment;
            set
            {
                if (RequestDTO != null && RequestDTO.OwnerComment != value)
                {
                    RequestDTO.OwnerComment = value;
                    OnPropertyChanged(nameof(OwnerComment));
                }
            }
        }

        public string NewDatesStatus => RequestDTO.AreNewDatesAvailable ? "Dostupno" : "Nedostupno";
        public System.Windows.Media.Brush NewDatesStatusColor => RequestDTO.AreNewDatesAvailable ? System.Windows.Media.Brushes.Green : System.Windows.Media.Brushes.Red;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public ObservableCollection<RescheduleRequestDisplay> RescheduleRequests { get; set; }

    public RescheduleRequestsViewModel()
    {
        _requestRepo = new RescheduleRequestRepository();
        _userRepo = new UserRepository();
        _accommodationRepo = new AccommodationRepository();
        _reservationService = new RescheduleReservationService(new ReservationRepository());

        LoadRecentRequests();
    }

    public void LoadRecentRequests()
    {
        var recentRequests = _requestRepo.GetRequestsFromLastMonth()
                     .Where(r => r.Status == RequestStatus.Pending)
                     .ToList();

        var displayList = recentRequests.Select(MapToDisplay).ToList();
        RescheduleRequests = new ObservableCollection<RescheduleRequestDisplay>(displayList);
        OnPropertyChanged(nameof(RescheduleRequests));
    }

    private RescheduleRequestDisplay MapToDisplay(RescheduleRequest req)
    {
        var guest = _userRepo.GetById(req.GuestId);
        var accommodation = _accommodationRepo.GetById(req.AccommodationId);
        req.AreNewDatesAvailable = _requestRepo.AreDatesAvailable(
            req.AccommodationId,
            req.NewStartDate,
            req.NewEndDate,
            req.ReservationId
        );

        return new RescheduleRequestDisplay
        {
            RequestDTO = RescheduleRequestDTO.FromModel(req),
            GuestName = guest?.Username ?? "Nepoznat gost",
            AccommodationName = accommodation?.Name ?? "Nepoznato"
        };
    }

    public void ApproveRequest(RescheduleRequestDisplay display)
    {
        if (display == null) return;
        _reservationService.ApplyReschedule(display.RequestDTO);
        _reservationService.Approve(display.RequestDTO);
        _requestRepo.Update(display.RequestDTO.ToModel());
        RescheduleRequests.Remove(display);
    }

    public void RejectRequest(RescheduleRequestDisplay display)
    {
        if (display == null) return;
        _reservationService.Reject(display.RequestDTO, display.RequestDTO.OwnerComment);
        _requestRepo.Update(display.RequestDTO.ToModel());
        RescheduleRequests.Remove(display);
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
