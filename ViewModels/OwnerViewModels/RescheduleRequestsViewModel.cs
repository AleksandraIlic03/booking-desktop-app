using BookingApp.Model.OwnerModel;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Repository;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using BookingApp.Model.GuestModel;
using BookingApp.Repository.GuestRepository;

public class RescheduleRequestsViewModel : INotifyPropertyChanged
{
    private readonly RescheduleRequestRepository _requestRepo;
    private readonly ReservationRepository _reservationRepo;
    private readonly UserRepository _userRepo;
    private readonly AccommodationRepository _accommodationRepo;

    public class RescheduleRequestDisplay : INotifyPropertyChanged
    {
        public RescheduleRequest Request { get; set; }
        public string GuestName { get; set; }
        public string AccommodationName { get; set; }

        public DateTime OldStartDate => Request?.OldStartDate ?? DateTime.MinValue;
        public DateTime OldEndDate => Request?.OldEndDate ?? DateTime.MinValue;
        public DateTime NewStartDate => Request?.NewStartDate ?? DateTime.MinValue;
        public DateTime NewEndDate => Request?.NewEndDate ?? DateTime.MinValue;

        public string OwnerComment
        {
            get => Request?.OwnerComment;
            set
            {
                if (Request != null && Request.OwnerComment != value)
                {
                    Request.OwnerComment = value;
                    OnPropertyChanged(nameof(OwnerComment));
                }
            }
        }

        public string NewDatesStatus => Request.AreNewDatesAvailable ? "Dostupno" : "Nedostupno";
        public System.Windows.Media.Brush NewDatesStatusColor =>
            Request.AreNewDatesAvailable ? System.Windows.Media.Brushes.Green : System.Windows.Media.Brushes.Red;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public ObservableCollection<RescheduleRequestDisplay> RescheduleRequests { get; set; }

    public RescheduleRequestsViewModel()
    {
        _requestRepo = new RescheduleRequestRepository();
        _reservationRepo = new ReservationRepository();
        _userRepo = new UserRepository();
        _accommodationRepo = new AccommodationRepository();
        LoadRecentRequests();
    }

   public void LoadRecentRequests()
{
    var recentRequests = _requestRepo.GetRequestsFromLastMonth();

    var displayList = recentRequests
        .Select(MapToDisplay)
        .ToList();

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
        Request = req,
        GuestName = guest?.Username ?? "Nepoznat gost",
        AccommodationName = accommodation?.Name ?? "Nepoznato"
    };
}


    
    public void ApproveRequest(RescheduleRequestDisplay display)
    {
        if (display == null) return;

        DeleteOverlappingReservations(display.Request);
        UpdateOrCreateReservation(display.Request);
        FinalizeRequestApproval(display.Request);

        RescheduleRequests.Remove(display);
    }

    private void DeleteOverlappingReservations(RescheduleRequest request)
    {
        var overlapping = _reservationRepo.GetAll()
            .Where(r => r.AccommodationId == request.AccommodationId
                        && r.Id != request.ReservationId
                        && DatesOverlap(
                            r.StartDate,
                            r.StartDate.AddDays(r.NumberOfNights - 1),
                            request.NewStartDate,
                            request.NewEndDate))
            .ToList();

        foreach (var res in overlapping)
        {
            _reservationRepo.Delete(res);
        }
    }

    private void UpdateOrCreateReservation(RescheduleRequest request)
    {
        var original = _reservationRepo.GetById(request.ReservationId);
        if (original != null)
        {
            original.StartDate = request.NewStartDate;
            original.NumberOfNights = DaysBetween(request.NewStartDate, request.NewEndDate);
            _reservationRepo.Update(original);
        }
        else
        {
            var newRes = new Reservation
            {
                Id = _reservationRepo.NextId(),
                GuestId = request.GuestId,
                AccommodationId = request.AccommodationId,
                StartDate = request.NewStartDate,
                NumberOfNights = DaysBetween(request.NewStartDate, request.NewEndDate),
                NumberOfGuests = 1,
                IsReviewedByOwner = false
            };
            _reservationRepo.Add(newRes);
        }
    }

    private void FinalizeRequestApproval(RescheduleRequest request)
    {
        request.Status = RequestStatus.Approved;
        request.OwnerComment = "";
        _requestRepo.Update(request);
    }

    private int DaysBetween(DateTime start, DateTime end) => (end - start).Days + 1;

    private bool DatesOverlap(DateTime start1, DateTime end1, DateTime start2, DateTime end2) =>
        start1 <= end2 && start2 <= end1;

    public void RejectRequest(RescheduleRequestDisplay display)
    {
        if (display == null) return;

        display.Request.Status = RequestStatus.Rejected;
        if (string.IsNullOrEmpty(display.Request.OwnerComment))
            display.Request.OwnerComment = "Zahtev odbijen.";

        _requestRepo.Update(display.Request);
        RescheduleRequests.Remove(display);
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged(string name) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
