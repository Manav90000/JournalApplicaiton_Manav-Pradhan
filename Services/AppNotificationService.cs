namespace MindFlow.Services;

public class AppNotificationService
{
    public event Action? OnLockAppRequested;
    public event Action? OnThemeChanged;

    public void RequestLockApp()
    {
        OnLockAppRequested?.Invoke();
    }

    public void NotifyThemeChanged()
    {
        OnThemeChanged?.Invoke();
    }
}
