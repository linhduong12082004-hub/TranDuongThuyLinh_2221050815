using System.ComponentModel.DataAnnotations;

namespace DemoMVC.Models;

public class ExamResult
{
    public int Id { get; set; }
    [Required, StringLength(30)] public string Code { get; set; } = string.Empty;
    public int ExamRegistrationId { get; set; }
    public ExamRegistration? ExamRegistration { get; set; }
    [Range(0, 25)] public decimal ListeningScore { get; set; }
    [Range(0, 25)] public decimal SpeakingScore { get; set; }
    [Range(0, 25)] public decimal ReadingScore { get; set; }
    [Range(0, 25)] public decimal WritingScore { get; set; }
    public decimal TotalScore { get; set; }
    [StringLength(40)] public string Status { get; set; } = "Chua nhap du diem";
    [StringLength(30)] public string ResultLabel { get; set; } = "Chua xac dinh";
    [DataType(DataType.Date)] public DateTime EnteredAt { get; set; }
    [StringLength(450)] public string? EnteredById { get; set; }
    [StringLength(450)] public string? ApprovedById { get; set; }
    [DataType(DataType.Date)] public DateTime? ApprovedAt { get; set; }
    [StringLength(500)] public string? Note { get; set; }
    public bool IsDemoData { get; set; }
    public ICollection<ScoreChangeHistory> Histories { get; set; } = new List<ScoreChangeHistory>();
}

public class ScoreChangeHistory
{
    public int Id { get; set; }
    public int ExamResultId { get; set; }
    public ExamResult? ExamResult { get; set; }
    [StringLength(30)] public string SkillCode { get; set; } = string.Empty;
    public decimal? OldScore { get; set; }
    public decimal NewScore { get; set; }
    [StringLength(500)] public string Reason { get; set; } = string.Empty;
    [StringLength(450)] public string? ChangedById { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}

public class AppealRequest
{
    public int Id { get; set; }
    [Required, StringLength(30)] public string Code { get; set; } = string.Empty;
    public int ExamResultId { get; set; }
    public ExamResult? ExamResult { get; set; }
    [StringLength(100)] public string RequestedSkills { get; set; } = string.Empty;
    [StringLength(500)] public string Reason { get; set; } = string.Empty;
    [StringLength(40)] public string Status { get; set; } = "Moi tiep nhan";
    public decimal? ReassessedListening { get; set; }
    public decimal? ReassessedSpeaking { get; set; }
    public decimal? ReassessedReading { get; set; }
    public decimal? ReassessedWriting { get; set; }
    [StringLength(450)] public string? ReceivedById { get; set; }
    [StringLength(450)] public string? HandledById { get; set; }
    [StringLength(450)] public string? ApprovedById { get; set; }
    [DataType(DataType.Date)] public DateTime SubmittedAt { get; set; }
    [DataType(DataType.Date)] public DateTime? CompletedAt { get; set; }
    [StringLength(500)] public string? Note { get; set; }
    public bool IsDemoData { get; set; }
    public ICollection<AppealHistory> Histories { get; set; } = new List<AppealHistory>();
}

public class AppealHistory
{
    public int Id { get; set; }
    public int AppealRequestId { get; set; }
    public AppealRequest? AppealRequest { get; set; }
    [StringLength(40)] public string Status { get; set; } = string.Empty;
    [StringLength(500)] public string? Note { get; set; }
    [StringLength(450)] public string? ChangedById { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}

public class CertificateIssue
{
    public int Id { get; set; }
    [Required, StringLength(40)] public string Code { get; set; } = string.Empty;
    public int ExamResultId { get; set; }
    public ExamResult? ExamResult { get; set; }
    public int AchievementLevelId { get; set; }
    public AchievementLevel? AchievementLevel { get; set; }
    [StringLength(40)] public string Status { get; set; } = "Nhap";
    [DataType(DataType.Date)] public DateTime? IssuedAt { get; set; }
    [StringLength(450)] public string? ApprovedById { get; set; }
    [StringLength(500)] public string? Note { get; set; }
    public bool IsDemoData { get; set; }
}
