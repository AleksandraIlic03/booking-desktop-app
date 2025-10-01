using BookingApp.ViewModels;
using System;
using System.Threading;
using System.Threading.Tasks;

public class DemoModeService
{
    private readonly GuideHomeViewModel _vm;
    private CancellationTokenSource _cts;

    public DemoModeService(GuideHomeViewModel vm)
    {
        _vm = vm;
    }

    public void StartDemo()
    {
        if (_cts != null) return;
        _cts = new CancellationTokenSource();
        RunDemo(_cts.Token);
    }

    public void StopDemo()
    {
        _cts?.Cancel();
        _cts = null;
    }

    private async void RunDemo(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                // 1. Prikazi TodayTours tab
                _vm.ChangeTabCommand.Execute(0);
                await SafeDelay(1000, token);

                // 2. Prikazi FinishedTours tab
                _vm.ChangeTabCommand.Execute(1);
                await SafeDelay(1000, token);

                // 3. Vratimo se na TodayTours tab
                _vm.ChangeTabCommand.Execute(0);
                await SafeDelay(1000, token);

                // Demo se ciklično ponavlja
            }
        }
        catch (OperationCanceledException)
        {
            // Očekivano kada demo bude zaustavljen
        }
    }

    private async Task SafeDelay(int milliseconds, CancellationToken token)
    {
        try
        {
            await Task.Delay(milliseconds, token);
        }
        catch (TaskCanceledException)
        {
        }
    }
}
