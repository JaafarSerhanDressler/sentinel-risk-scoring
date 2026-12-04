using System.Net.Http.Json;
using RiskScoring.Shared.Models;

namespace RiskScoring.Client.Services;

/// <summary>Typed gateway to the Sentinel API (which fronts the ML Fabric).</summary>
public class ApiClient
{
    private readonly HttpClient _http;
    public ApiClient(HttpClient http) => _http = http;

    public Task<List<Participant>?> GetParticipantsAsync() =>
        _http.GetFromJsonAsync<List<Participant>>("api/participants");

    public Task<ParticipantDetail?> GetParticipantAsync(string id) =>
        _http.GetFromJsonAsync<ParticipantDetail>($"api/participants/{id}");

    public Task<List<Programme>?> GetProgrammesAsync() =>
        _http.GetFromJsonAsync<List<Programme>>("api/programmes");

    public Task<ProgrammeDetail?> GetProgrammeAsync(string code) =>
        _http.GetFromJsonAsync<ProgrammeDetail>($"api/programmes/{Uri.EscapeDataString(code)}");

    public Task<List<FabricRun>?> GetRunsAsync(int take = 8) =>
        _http.GetFromJsonAsync<List<FabricRun>>($"api/runs?take={take}");

    public Task<List<DataSource>?> GetDataSourcesAsync() =>
        _http.GetFromJsonAsync<List<DataSource>>("api/datasources");

    public Task<KpiSummary?> GetKpisAsync() =>
        _http.GetFromJsonAsync<KpiSummary>("api/dashboard/kpis");

    public Task<List<RiskDistributionBucket>?> GetRiskDistributionAsync() =>
        _http.GetFromJsonAsync<List<RiskDistributionBucket>>("api/dashboard/risk-distribution");

    public Task<List<ThroughputPoint>?> GetThroughputAsync() =>
        _http.GetFromJsonAsync<List<ThroughputPoint>>("api/dashboard/throughput");

    public Task<ModelMetrics?> GetMetricsAsync() =>
        _http.GetFromJsonAsync<ModelMetrics>("api/admin/metrics");

    public Task<List<AssessmentRun>?> GetAssessmentsAsync(int take = 8) =>
        _http.GetFromJsonAsync<List<AssessmentRun>>($"api/assessments?take={take}");

    public Task<List<LogEntry>?> GetLogsAsync(string? level = null, int take = 60) =>
        _http.GetFromJsonAsync<List<LogEntry>>($"api/logs?take={take}" + (level is null ? "" : $"&level={level}"));

    public async Task<ScoreResponse?> RunAssessmentAsync(ScoreRequest request)
    {
        var resp = await _http.PostAsJsonAsync("api/assessments", request);
        return resp.IsSuccessStatusCode ? await resp.Content.ReadFromJsonAsync<ScoreResponse>() : null;
    }

    public async Task<AuthUser?> LoginAsync(LoginRequest request)
    {
        var resp = await _http.PostAsJsonAsync("api/auth/login", request);
        return resp.IsSuccessStatusCode ? await resp.Content.ReadFromJsonAsync<AuthUser>() : null;
    }

    public async Task<bool> IsRouteAllowedAsync(string route, string role)
    {
        var encodedRoute = Uri.EscapeDataString(route);
        var encodedRole = Uri.EscapeDataString(role);
        var result = await _http.GetFromJsonAsync<RouteAccessResponse>($"api/auth/access?route={encodedRoute}&role={encodedRole}");
        return result?.Allowed ?? true;
    }

    public Task<List<ActionRecord>?> GetParticipantActionsAsync(string participantId) =>
        _http.GetFromJsonAsync<List<ActionRecord>>($"api/participants/{participantId}/actions");

    public async Task<ActionRecord?> AddParticipantActionAsync(string participantId, ActionRecordRequest request)
    {
        var resp = await _http.PostAsJsonAsync($"api/participants/{participantId}/actions", request);
        return resp.IsSuccessStatusCode ? await resp.Content.ReadFromJsonAsync<ActionRecord>() : null;
    }

    public Task<List<AppNotification>?> GetNotificationsAsync(bool unreadOnly = false, int take = 20) =>
        _http.GetFromJsonAsync<List<AppNotification>>($"api/notifications?unreadOnly={unreadOnly.ToString().ToLowerInvariant()}&take={take}");

    public async Task<AppNotification?> MarkNotificationReadAsync(string id)
    {
        var resp = await _http.PostAsync($"api/notifications/{id}/read", null);
        return resp.IsSuccessStatusCode ? await resp.Content.ReadFromJsonAsync<AppNotification>() : null;
    }

    public Task<List<FollowUpTask>?> GetFollowUpsAsync(bool openOnly = true) =>
        _http.GetFromJsonAsync<List<FollowUpTask>>($"api/followups?openOnly={openOnly.ToString().ToLowerInvariant()}");

    public async Task<FollowUpTask?> CompleteFollowUpAsync(string id, CompleteFollowUpRequest request)
    {
        var resp = await _http.PostAsJsonAsync($"api/followups/{id}/complete", request);
        return resp.IsSuccessStatusCode ? await resp.Content.ReadFromJsonAsync<FollowUpTask>() : null;
    }

    private class RouteAccessResponse
    {
        public bool Allowed { get; set; }
    }
}
