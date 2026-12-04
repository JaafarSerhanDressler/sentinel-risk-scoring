using Microsoft.JSInterop;
using RiskScoring.Shared.Models;

namespace RiskScoring.Client.Services;

/// <summary>Holds the authenticated user and the PWA install state.</summary>
public class AppState
{
    private readonly IJSRuntime _js;
    private readonly ApiClient _api;
    private const string Key = "sentinel.user";

    public AuthUser? User { get; private set; }
    public bool IsAuthenticated => User is not null;
    public bool CanInstall { get; private set; }
    public List<AppNotification> Notifications { get; private set; } = new();
    public int UnreadNotifications => Notifications.Count(n => !n.IsRead);

    public event Action? Changed;

    public AppState(IJSRuntime js, ApiClient api)
    {
        _js = js;
        _api = api;
    }

    public async Task EnsureLoadedAsync()
    {
        if (User is not null) return;
        try
        {
            var json = await _js.InvokeAsync<string?>("sentinel.store.get", Key);
            if (!string.IsNullOrWhiteSpace(json))
                User = System.Text.Json.JsonSerializer.Deserialize<AuthUser>(json);
        }
        catch { /* storage unavailable */ }
    }

    public async Task SignInAsync(AuthUser user)
    {
        User = user;
        try
        {
            var json = System.Text.Json.JsonSerializer.Serialize(user);
            await _js.InvokeVoidAsync("sentinel.store.set", Key, json);
        }
        catch { }
        Changed?.Invoke();
    }

    public async Task SignOutAsync()
    {
        User = null;
        try { await _js.InvokeVoidAsync("sentinel.store.remove", Key); } catch { }
        Changed?.Invoke();
    }

    public void SetCanInstall(bool value)
    {
        CanInstall = value;
        Changed?.Invoke();
    }

    public async Task<bool> CanAccessAsync(string route)
    {
        var role = User?.Role ?? "Frontline";
        try
        {
            return await _api.IsRouteAllowedAsync(route, role);
        }
        catch
        {
            return true;
        }
    }

    public async Task LoadNotificationsAsync(int take = 20)
    {
        Notifications = await _api.GetNotificationsAsync(unreadOnly: false, take: take) ?? new List<AppNotification>();
        Changed?.Invoke();
    }

    public async Task MarkNotificationReadAsync(string id)
    {
        var updated = await _api.MarkNotificationReadAsync(id);
        if (updated is null) return;
        var idx = Notifications.FindIndex(n => n.Id == id);
        if (idx >= 0) Notifications[idx] = updated;
        Changed?.Invoke();
    }
}
