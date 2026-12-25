using System.ComponentModel.DataAnnotations;

namespace DemoMVC.Models;

public class Exam
{
    public int Id { get; set; }
    [Required, StringLength(30)] public string Code { get; set; } = string.Empty;
    [Required, StringLength(150)] public string Name { get; set; } = string.Empty;
    [StringLength(500)] public string? Description { get; set; }
    public int LanguageId { get; set; }
    public Language? Language { get; set; }
    public int LanguageLevelId { get; set; }
    public LanguageLevel? LanguageLevel { get; set; }
    [StringLength(30)] public string Status { get; set; } = "Du kien";
    public bool IsDemoData { get; set; }
    public ICollection<ExamSession> Sessions { get; set; } = new List<ExamSession>();
}

public class ExamLocation
{
    public int Id { get; set; }
    [Required, StringLength(30)] public string Code { get; set; } = string.Empty;
    [Required, StringLength(150)] public string Name { get; set; } = string.Empty;
    [StringLength(300)] public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDemoData { get; set; }
    public ICollection<ExamRoom> Rooms { get; set; } = new List<ExamRoom>();
}

public class ExamRoom
{
    public int Id { get; set; }
    [Required, StringLength(30)] public string Code { get; set; } = string.Empty;
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int ExamLocationId { get; set; }
    public ExamLocation? ExamLocation { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDemoData { get; set; }
}

public class ExamSession
{
    public int Id { get; set; }
    [Required, StringLength(30)] public string Code { get; set; } = string.Empty;
    [Required, StringLength(150)] public string Name { get; set; } = string.Empty;
    public int ExamId { get; set; }
    public Exam? Exam { get; set; }
    public int? ExamLocationId { get; set; }
    public ExamLocation? ExamLocation { get; set; }
    public int? ExamRoomId { get; set; }
    public ExamRoom? ExamRoom { get; set; }
    [DataType(DataType.Date)] public DateTime RegistrationStart { get; set; }
    [DataType(DataType.Date)] public DateTime RegistrationEnd { get; set; }
    [DataType(DataType.Date)] public DateTime ExamDate { get; set; }
    public int MaxCandidates { get; set; } = 100;
    [StringLength(500)] public string? Note { get; set; }
    [StringLength(40)] public string Status { get; set; } = "Du kien";
    public bool IsDemoData { get; set; }
}

public class ExamRegistration
{
    public int Id { get; set; }
    [Required, StringLength(30)] public string Code { get; set; } = string.Empty;
    [Required, StringLength(30)] public string RegistrationNumber { get; set; } = string.Empty;
    public int CandidateId { get; set; }
    public Candidate? Candidate { get; set; }
    public int ExamId { get; set; }
    public Exam? Exam { get; set; }
    public int ExamSessionId { get; set; }
    public ExamSession? ExamSession { get; set; }
    [DataType(DataType.Date)] public DateTime RegistrationDate { get; set; }
    [StringLength(30)] public string Status { get; set; } = "Chua xac nhan";
    [DataType(DataType.Date)] public DateTime? ConfirmedAt { get; set; }
    [StringLength(450)] public string? ReceivedById { get; set; }
    [StringLength(500)] public string? Note { get; set; }
    public bool IsDemoData { get; set; }
}
