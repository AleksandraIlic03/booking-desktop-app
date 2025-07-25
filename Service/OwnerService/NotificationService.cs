using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BookingApp.Service.OwnerService
{
    class NotificationService
    {
        private CancellationTokenSource? _hideToastCts = null;
        private bool _isMouseOverToast = false;

        public event Action<string>? OnShowToast;
        public event Action? OnHideToast;

        public async Task ShowToastAsync(string message)
        {
            OnShowToast?.Invoke(message);

            _hideToastCts?.Cancel();
            _hideToastCts = new CancellationTokenSource();

            try
            {
                await Task.Delay(7000, _hideToastCts.Token);

                while (_isMouseOverToast)
                {
                    await Task.Delay(500);
                }

                OnHideToast?.Invoke();
            }
            catch (TaskCanceledException)
            {
                
            }
        }

        public void SetMouseOver(bool isOver)
        {
            _isMouseOverToast = isOver;
            if (!isOver)
            {
                _hideToastCts?.Cancel();
                _hideToastCts = new CancellationTokenSource();
            }
            else
            {
                _hideToastCts?.Cancel();
            }
        }

        public void CancelHide()
        {
            _hideToastCts?.Cancel();
        }
    }
}
