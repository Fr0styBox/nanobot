namespace Nanobot.DesktopAgent;

internal enum TrayStatus
{
    SetupRequired,
    Stopped,
    Running,
    Busy,
    Error
}

internal sealed class TrayStatusState
{
    public TrayStatus Status { get; private set; } = TrayStatus.Stopped;
    public string StatusText { get; private set; } = "Starting...";
    public bool IsRunning { get; private set; }
    public string? ActiveError { get; private set; }
    private bool _runningAtError;

    public void SetBusy(string text)
    {
        ActiveError = null;
        Status = TrayStatus.Busy;
        StatusText = text;
    }

    public void UpdateBusy(string text)
    {
        Status = TrayStatus.Busy;
        StatusText = text;
    }

    public void CompleteSuccess()
    {
        ActiveError = null;
    }

    public void RecordError(string message, bool isRunning)
    {
        IsRunning = isRunning;
        ActiveError = message;
        _runningAtError = isRunning;
        Status = TrayStatus.Error;
        StatusText = message;
    }

    public void ApplyPoll(bool isInstalled, bool isRunning, string? persistedLastError)
    {
        IsRunning = isRunning;
        if (ActiveError is not null)
        {
            if (!_runningAtError && isInstalled && isRunning)
            {
                ActiveError = null;
            }
            else
            {
                Status = TrayStatus.Error;
                StatusText = ActiveError;
                return;
            }
        }

        if (!isInstalled)
        {
            Status = TrayStatus.SetupRequired;
            StatusText = "Runtime setup required";
        }
        else if (isRunning)
        {
            Status = TrayStatus.Running;
            StatusText = "Gateway running";
        }
        else if (!string.IsNullOrWhiteSpace(persistedLastError))
        {
            Status = TrayStatus.Error;
            StatusText = persistedLastError;
        }
        else
        {
            Status = TrayStatus.Stopped;
            StatusText = "Gateway stopped";
        }
    }

    public void ApplyPollFailure()
    {
        if (ActiveError is not null)
        {
            Status = TrayStatus.Error;
            StatusText = ActiveError;
            return;
        }

        Status = TrayStatus.Error;
        StatusText = "Status check failed";
    }
}
