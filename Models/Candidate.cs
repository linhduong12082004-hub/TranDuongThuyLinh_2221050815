using System.ComponentModel.DataAnnotations;

namespace DemoMVC.Models;

public class Candidate
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    [Display(Name = "Ma thi sinh")]
    public string CandidateCode { get; set; } = string.Empty;

    [Required, StringLength(150)]
    [Display(Name = "Ho va ten")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Ngay sinh")]
    [DataType(DataType.Date)]
    public DateTime? DateOfBirth { get; set; }

    [StringLength(20)]
    [Display(Name = "Gioi tinh")]
    public string? Gender { get; set; }

    [StringLength(30)]
    [Display(Name = "CCCD/CMND")]
    public string? IdentityNumber { get; set; }

    [EmailAddress, StringLength(200)]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Phone, StringLength(20)]
    [Display(Name = "So dien thoai")]
    public string? PhoneNumber { get; set; }

    [StringLength(300)]
    [Display(Name = "Dia chi")]
    public string? Address { get; set; }

    [StringLength(200)]
    [Display(Name = "Don vi cong tac/truong hoc")]
    public string? Organization { get; set; }

    [Display(Name = "Hoat dong")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Ngay tao")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [StringLength(450)]
    public string? CreatedById { get; set; }

    [Display(Name = "Du lieu DEMO")]
    public bool IsDemoData { get; set; }
}
