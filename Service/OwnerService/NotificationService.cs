using BookingApp.DTO.GuestDTO;
using BookingApp.Model; 
using BookingApp.Repository;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;
namespace BookingApp.Service.OwnerService
{
    public class NotificationService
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
        public string BuildUnratedGuestsMessage(List<ReservationDTO> ungraded)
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
        public List<ReservationDTO> GetUnratedGuestStays(int ownerId)
        {
            var reservationRepo = new ReservationRepository();
            var guestRatingRepo = new GuestRatingRepository();
            var userRepo = new UserRepository(); 
            var now = DateTime.Now;
            return reservationRepo
                .GetGuestStaysForOwner(ownerId)
                .Where(r => !guestRatingRepo.HasRating(r.Id) &&
                            (now - r.EndDate).TotalDays >= 0 &&
                            (now - r.EndDate).TotalDays <= 5)
                .Select(r => new ReservationDTO
                {
                    Id = r.Id,
                    GuestName = userRepo.GetById(r.GuestId).Username, 
                    EndDate = r.EndDate
                })
                .ToList();
        }
        public void BindToUI(Border toast, TextBlock messageText, Button closeButton)
        {
            OnShowToast += message => Application.Current.Dispatcher.Invoke(() =>
            {
                messageText.Text = message;
                toast.Visibility = Visibility.Visible;
            });

            OnHideToast += () => Application.Current.Dispatcher.Invoke(() =>
            {
                toast.Visibility = Visibility.Collapsed;
            });

            toast.MouseEnter += (s, e) => SetMouseOver(true);
            toast.MouseLeave += (s, e) => SetMouseOver(false);

            closeButton.Click += (s, e) => CancelHide();
        }
        public async Task ShowUnratedGuestsToast(int ownerId)
        {
            var ungraded = GetUnratedGuestStays(ownerId);
            if (!ungraded.Any()) return;

            string message = BuildUnratedGuestsMessage(ungraded);
            await ShowToastAsync(message);
        }
    }
}