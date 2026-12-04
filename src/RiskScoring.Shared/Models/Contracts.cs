namespace RiskScoring.Shared.Models;

public class ScoreRequest
{
    public string ParticipantId { get; set; } = "";
    public List<string> DataSourceKeys { get; set; } = new();
    public string RequestedBy { get; set; } = "Alex Monroe";
}

public class ScoreResponse
{
    public AssessmentRun Run { get; set; } = new();
    public Participant Participant { get; set; } = new();
    public List<RiskEvent> RiskEvents { get; set; } = new();
    public List<MedicationEvent> MedicationEvents { get; set; } = new();
}

public class ParticipantDetail
{
    public Participant Participant { get; set; } = new();
    public List<RiskEvent> RiskEvents { get; set; } = new();
    public List<MedicationEvent> MedicationEvents { get; set; } = new();
    public List<RiskTrendPoint> Trend { get; set; } = new();
}

public class ProgrammeDetail
{
    public Programme Programme { get; set; } = new();
    public List<Participant> Participants { get; set; } = new();
}

public class LoginRequest
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}

public class AuthUser
{
    public string Name { get; set; } = "";
    public string Role { get; set; } = "";     // Frontline, Supervisor, Clinical, Administrator
    public string Email { get; set; } = "";
    public string Initials { get; set; } = "";
    public string Token { get; set; } = "";
}

public class ActionRecordRequest
{
    public string ParticipantId { get; set; } = "";
    public string Actor { get; set; } = "";
    public string ActorRole { get; set; } = "";
    public string? Note { get; set; }
    public List<ResponseActionCategory> Categories { get; set; } = new();
}

public class ActionRecord
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..10];
    public string ParticipantId { get; set; } = "";
    public string Actor { get; set; } = "";
    public string ActorRole { get; set; } = "";
    public DateTime Timestamp { get; set; }
    public string? Note { get; set; }
    public List<ResponseActionCategory> Categories { get; set; } = new();
}

public class AppNotification
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..10];
    public NotificationType Type { get; set; }
    public NotificationSeverity Severity { get; set; }
    public string Title { get; set; } = "";
    public string Message { get; set; } = "";
    public string? ParticipantId { get; set; }
    public string? ParticipantName { get; set; }
    public DateTime Timestamp { get; set; }
    public bool IsRead { get; set; }
}

public class FollowUpTask
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..10];
    public string ParticipantId { get; set; } = "";
    public string ParticipantName { get; set; } = "";
    public string RiskSummary { get; set; } = "";
    public string TaskTitle { get; set; } = "";
    public DateTime DueAt { get; set; }
    public bool IsOverdue { get; set; }
    public AlertClass AlertClass { get; set; }
    public FollowUpStatus Status { get; set; }
    public string? LastEscalationNote { get; set; }
}

public class CompleteFollowUpRequest
{
    public string CompletedBy { get; set; } = "";
    public string? Note { get; set; }
    public bool RecordAsAction { get; set; }
    public bool Reassign { get; set; }
}
