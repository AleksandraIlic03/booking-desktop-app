using BookingApp.Model.OwnerModel;
using BookingApp.Model.GuestModel;
using BookingApp.Repository;
using BookingApp.Repository.GuestRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BookingApp.Repository.OwnerRepository;

namespace BookingApp.Service.OwnerService
{
    internal class NotificationService
    {
        private CancellationTokenSource? _hideToastCts = null;
        private bool _isMouseOverToast = false;
        public event Action<string>? OnShowToast;
        public event Action? OnHideToast;
        private readonly int _displayDurationMs = 7000; 
        private readonly int _hoverDelayMs = 2000;     
        public void SetMouseOver(bool isOver)
        {
            _isMouseOverToast = isOver;

            if (!isOver)
            {           
                _hideToastCts?.Cancel();
                _hideToastCts = new CancellationTokenSource();
                _ = HideToastAfterHoverDelayAsync(_hideToastCts.Token);
            }
            else
            {           
                _hideToastCts?.Cancel();
            }
        }
        public void CancelHide() => _hideToastCts?.Cancel();
        public async Task ShowToastAsync(string message)
        {
            OnShowToast?.Invoke(message);
            _hideToastCts?.Cancel();
            _hideToastCts = new CancellationTokenSource();
            try
            {
                await Task.Delay(_displayDurationMs, _hideToastCts.Token);
                while (_isMouseOverToast)
                    await Task.Delay(500);
                OnHideToast?.Invoke();
            }
            catch (TaskCanceledException) { }
        }
        private async Task HideToastAfterHoverDelayAsync(CancellationToken token)
        {
            try
            {          
                await Task.Delay(_hoverDelayMs, token);
                if (!_isMouseOverToast)
                    OnHideToast?.Invoke();
            }
            catch (TaskCanceledException) { }
        }
        public string BuildUnratedGuestsMessage(List<Reservation> ungraded)
        {
            var now = DateTime.Now;
            var groupByDaysLeft = ungraded
                .GroupBy(s => 5 - (int)(now - s.EndDate).TotalDays)
                .OrderBy(g => g.Key)
                .ToDictionary(g => g.Key, g => g.Count());
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"🔔 Broj neocenjenih gostiju: {ungraded.Count}");
            foreach (var kvp in groupByDaysLeft.Where(kvp => kvp.Key == 1 || kvp.Key == 2))
            {
                string dayText = kvp.Key == 1 ? "⚠️ Ističe za 1 dan" : $"📅 Ističe za {kvp.Key} dana";
                sb.AppendLine($"{dayText}: {kvp.Value} {(kvp.Value == 1 ? "gost" : "gosta")}");
            }
            return sb.ToString();
        }
        public List<Reservation> GetUnratedGuestStays(int ownerId)
        {
            var reservationRepo = new ReservationRepository();
            var guestRatingRepo = new GuestRatingRepository();
            var now = DateTime.Now;
            return reservationRepo.GetGuestStaysForOwner(ownerId)
                .Where(s => !guestRatingRepo.HasRating(s.Id))
                .Where(s => (now - s.EndDate).TotalDays <= 5 && (now - s.EndDate).TotalDays >= 0)
                .ToList();
        }
    }
}
