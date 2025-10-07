using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BookingApp.Service.OwnerService;
using System.Windows.Controls;
using System.Windows;

namespace BookingApp.Service
{
    public class CancelToastService
    {
        private readonly CancelNotificationService _cancelNotificationService;
        private CancellationTokenSource _toastCts;
        private bool _isMouseOverToast = false;
        private const int ToastDurationMs = 7000;

        public event Action<string> OnShowToast;
        public event Action OnHideToast;

        public CancelToastService(CancelNotificationService cancelNotificationService)
        {
            _cancelNotificationService = cancelNotificationService;
            _cancelNotificationService.OnCancelReservationForOwner += (ownerId, message) => OnShowToast?.Invoke(message);
        }

        public void ShowUnreadNotifications(int ownerId)
        {
            var unread = _cancelNotificationService.GetNotificationsForOwner(ownerId)
                          .Where(n => !n.IsRead)
                          .OrderByDescending(n => n.SentDate)
                          .ToList();

            if (!unread.Any()) return;

            string message;
            if (unread.Count == 1)
            {
                message = unread.First().Message;
            }
            else
            {
                message = $"Imate {unread.Count} otkazane rezervacije:\n" +
                          string.Join("\n", unread.Select(n => $"• {n.Message.Replace("Otkazana je rezervacija za smeštaj ", "")}"));
            }

            OnShowToast?.Invoke(message);
            ScheduleHide();
        }

        public void MouseEnter() => _isMouseOverToast = true;

        public void MouseLeave()
        {
            _isMouseOverToast = false;
            ScheduleHide();
        }

        public void CloseToast()
        {
            _toastCts?.Cancel();
            OnHideToast?.Invoke();
        }

        public void MarkAllAsRead(int ownerId)
        {
            var unread = _cancelNotificationService.GetNotificationsForOwner(ownerId).Where(n => !n.IsRead);
            foreach (var n in unread)
                _cancelNotificationService.MarkAsRead(n.Id);
        }

        private async void ScheduleHide()
        {
            _toastCts?.Cancel();
            _toastCts = new CancellationTokenSource();

            try
            {
                await Task.Delay(ToastDurationMs, _toastCts.Token);
                while (_isMouseOverToast)
                    await Task.Delay(500);

                OnHideToast?.Invoke();
            }
            catch (TaskCanceledException) { }
        }
        public void BindToUI(Border toast, TextBlock messageText, Button closeButton, int currentOwnerId)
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

            toast.MouseEnter += (s, e) => MouseEnter();
            toast.MouseLeave += async (s, e) =>
            {
                await Task.Delay(500);
                MouseLeave();
            };

            closeButton.Click += (s, e) =>
            {
                CloseToast();
                MarkAllAsRead(currentOwnerId);
            };
        }

    }
}
