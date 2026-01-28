using Microsoft.Maui.Storage;

namespace MindFlow.Services;

public class SecurityService
{
    private const string PinKey = "user_pin";

    public event Action? OnLockStateChanged;

    public async Task<bool> HasPinAsync()
    {
        try 
        {
            var pin = await SecureStorage.Default.GetAsync(PinKey);
            return !string.IsNullOrEmpty(pin);
        }
        catch
        {
            var pin = Preferences.Default.Get(PinKey, string.Empty);
            return !string.IsNullOrEmpty(pin);
        }
    }

    public async Task SetPinAsync(string pin)
    {
        try
        {
            await SecureStorage.Default.SetAsync(PinKey, pin);
        }
        catch
        {
            Preferences.Default.Set(PinKey, pin);
        }
    }

    public async Task<bool> VerifyPinAsync(string inputPin)
    {
        string? stored = null;
        try
        {
            stored = await SecureStorage.Default.GetAsync(PinKey);
        }
        catch
        {
            stored = Preferences.Default.Get(PinKey, string.Empty);
        }
        return stored == inputPin;
    }

    public void RemovePin()
    {
        try
        {
            SecureStorage.Default.Remove(PinKey);
        }
        catch { }
        Preferences.Default.Remove(PinKey);
    }

    public void LockApplication()
    {
        OnLockStateChanged?.Invoke();
    }
}
