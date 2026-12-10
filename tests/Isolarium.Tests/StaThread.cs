using System.Threading;
using Isolarium.Tests.Localization;

namespace Isolarium.Tests;

/// <summary>WPF-Elemente brauchen einen STA-Thread; xUnit startet Tests auf MTA-Threads.</summary>
internal static class StaThread
{
    /// <summary>Führt <paramref name="action"/> auf einem eigenen STA-Thread mit deutscher Oberfläche aus.</summary>
    public static void Run(Action action)
    {
        Exception? error = null;
        var thread = new Thread(() =>
        {
            try
            {
                using var _ = new CultureScope("de-DE");
                action();
            }
            catch (Exception ex)
            {
                error = ex;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (error is not null)
            throw new Xunit.Sdk.XunitException("Fehler im STA-Thread: " + error);
    }
}
