using DemoMVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Data;

public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Candidate> Candidates => Set<Candidate>();
    public DbSet<Language> Languages => Set<Language>();
    public DbSet<LanguageLevel> LanguageLevels => Set<LanguageLevel>();
    public DbSet<ExamSkill> ExamSkills => Set<ExamSkill>();
    public DbSet<ExamScoreConfiguration> ExamScoreConfigurations => Set<ExamScoreConfiguration>();
    public DbSet<AchievementLevel> AchievementLevels => Set<AchievementLevel>();
    public DbSet<Exam> Exams => Set<Exam>();
    public DbSet<ExamLocation> ExamLocations => Set<ExamLocation>();
    public DbSet<ExamRoom> ExamRooms => Set<ExamRoom>();
    public DbSet<ExamSession> ExamSessions => Set<ExamSession>();
    public DbSet<ExamRegistration> ExamRegistrations => Set<ExamRegistration>();
    public DbSet<ExamResult> ExamResults => Set<ExamResult>();
    public DbSet<ScoreChangeHistory> ScoreChangeHistories => Set<ScoreChangeHistory>();
    public DbSet<AppealRequest> AppealRequests => Set<AppealRequest>();
    public DbSet<AppealHistory> AppealHistories => Set<AppealHistory>();
    public DbSet<CertificateIssue> CertificateIssues => Set<CertificateIssue>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Candidate>(entity =>
        {
            entity.HasIndex(x => x.CandidateCode).IsUnique();
            entity.HasIndex(x => x.IdentityNumber);
            entity.Property(x => x.FullName).HasMaxLength(150);
        });

        builder.Entity<Language>()
            .HasIndex(x => x.Code).IsUnique();

        builder.Entity<LanguageLevel>(entity =>
        {
            entity.HasIndex(x => new { x.LanguageId, x.Code }).IsUnique();
            entity.HasOne(x => x.Language)
                .WithMany(x => x.Levels)
                .HasForeignKey(x => x.LanguageId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ExamSkill>()
            .HasIndex(x => x.Code).IsUnique();

        builder.Entity<AchievementLevel>()
            .HasIndex(x => x.Code).IsUnique();

        builder.Entity<Exam>()
            .HasIndex(x => x.Code).IsUnique();
        builder.Entity<Exam>()
            .HasOne(x => x.Language).WithMany().HasForeignKey(x => x.LanguageId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Exam>()
            .HasOne(x => x.LanguageLevel).WithMany().HasForeignKey(x => x.LanguageLevelId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ExamLocation>().HasIndex(x => x.Code).IsUnique();
        builder.Entity<ExamRoom>(entity =>
        {
            entity.HasIndex(x => new { x.ExamLocationId, x.Code }).IsUnique();
            entity.HasOne(x => x.ExamLocation).WithMany(x => x.Rooms).HasForeignKey(x => x.ExamLocationId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<ExamSession>(entity =>
        {
            entity.HasIndex(x => x.Code).IsUnique();
            entity.HasOne(x => x.Exam).WithMany(x => x.Sessions).HasForeignKey(x => x.ExamId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ExamLocation).WithMany().HasForeignKey(x => x.ExamLocationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ExamRoom).WithMany().HasForeignKey(x => x.ExamRoomId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<ExamRegistration>(entity =>
        {
            entity.HasIndex(x => x.Code).IsUnique();
            entity.HasIndex(x => x.RegistrationNumber).IsUnique();
            entity.HasIndex(x => new { x.CandidateId, x.ExamSessionId }).IsUnique();
            entity.HasOne(x => x.Candidate).WithMany().HasForeignKey(x => x.CandidateId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Exam).WithMany().HasForeignKey(x => x.ExamId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ExamSession).WithMany().HasForeignKey(x => x.ExamSessionId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<ExamResult>(entity =>
        {
            entity.HasIndex(x => x.Code).IsUnique();
            entity.HasIndex(x => x.ExamRegistrationId).IsUnique();
            entity.HasOne(x => x.ExamRegistration).WithMany().HasForeignKey(x => x.ExamRegistrationId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<ScoreChangeHistory>()
            .HasOne(x => x.ExamResult).WithMany(x => x.Histories).HasForeignKey(x => x.ExamResultId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<AppealRequest>(entity =>
        {
            entity.HasIndex(x => x.Code).IsUnique();
            entity.HasOne(x => x.ExamResult).WithMany().HasForeignKey(x => x.ExamResultId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<AppealHistory>()
            .HasOne(x => x.AppealRequest).WithMany(x => x.Histories).HasForeignKey(x => x.AppealRequestId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<CertificateIssue>(entity =>
        {
            entity.HasIndex(x => x.Code).IsUnique();
            entity.HasIndex(x => x.ExamResultId).IsUnique();
            entity.HasOne(x => x.ExamResult).WithMany().HasForeignKey(x => x.ExamResultId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.AchievementLevel).WithMany().HasForeignKey(x => x.AchievementLevelId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
