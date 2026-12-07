using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace TunnelGate.Core;

public sealed class SingleInstanceManager : IDisposable
{
    private const string MutexName = "Local\\TunnelGate.Native.SingleInstance";
    private const string ActivationEventName = "Local\\TunnelGate.Native.Activate";
    private Mutex? _mutex;
    private bool _ownsMutex;
    private CancellationTokenSource? _activationCancellation;

    public bool TryAcquire()
    {
        _mutex = new Mutex(initiallyOwned: true, MutexName, out var createdNew);
        _ownsMutex = createdNew;
        return createdNew;
    }

    public void StartActivationListener(Action activate)
    {
        _activationCancellation = new CancellationTokenSource();
        var token = _activationCancellation.Token;
        _ = Task.Run(() =>
        {
            using var signal = new EventWaitHandle(false, EventResetMode.AutoReset, ActivationEventName);
            while (!token.IsCancellationRequested)
            {
                if (!signal.WaitOne(500)) continue;
                if (!token.IsCancellationRequested) activate();
            }
        }, token);
    }

    private static void SignalExistingInstance()
    {
        try
        {
            using var signal = new EventWaitHandle(false, EventResetMode.AutoReset, ActivationEventName);
            signal.Set();
        }
        catch { }
    }

    public static void ActivateExistingInstance()
    {
        try
        {
            SignalExistingInstance();
            var currentProcessId = Environment.ProcessId;
            var process = Process.GetProcessesByName("TunnelGate")
                .Where(p => p.Id != currentProcessId)
                .OrderByDescending(p => p.StartTime)
                .FirstOrDefault();

            if (process is null) return;

            var targetProcessId = process.Id;
            EnumWindows((handle, _) =>
            {
                GetWindowThreadProcessId(handle, out var ownerProcessId);
                if (ownerProcessId != targetProcessId) return true;
                ShowWindow(handle, IsIconic(handle) ? Restore : ShowNormal);
                SetForegroundWindow(handle);
                return false;
            }, IntPtr.Zero);
        }
        catch
        {
            // A second launch must still exit even if Windows denies window activation.
        }
    }

    public void Dispose()
    {
        _activationCancellation?.Cancel();
        _activationCancellation?.Dispose();
        _activationCancellation = null;
        if (_mutex is null) return;
        try
        {
            if (_ownsMutex) _mutex.ReleaseMutex();
        }
        catch (ApplicationException) { }
        finally
        {
            _mutex.Dispose();
            _mutex = null;
        }
    }

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll")]
    private static extern bool IsIconic(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc callback, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

    private const int ShowNormal = 1;
    private const int Restore = 9;
    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
}
