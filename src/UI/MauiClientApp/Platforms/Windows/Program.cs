using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using WinRT;

namespace MauiClientApp.WinUI;

/// <summary>
/// Windows entry point. The generated one has no [STAThread], so the UI thread ran as MTA and
/// WebView2 (used by BlazorWebView) failed with "Cannot change thread mode after it is set".
/// </summary>
public static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ComWrappersSupport.InitializeComWrappers();
        Microsoft.UI.Xaml.Application.Start(callbackParams =>
        {
            var context = new DispatcherQueueSynchronizationContext(DispatcherQueue.GetForCurrentThread());
            SynchronizationContext.SetSynchronizationContext(context);
            _ = new App();
        });
    }
}
