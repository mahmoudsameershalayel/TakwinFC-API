using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using Takwin.Data.DBEntities;
using Takwin.Data.DBEntities.Identity;
using TakwinFC.Data.DBEntities;
using Document = Takwin.Data.DBEntities.Document;
using Match = Takwin.Data.DBEntities.Match;

namespace Takwin.Infrastructure.Data;

public class TakwinFCDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
{
    public TakwinFCDbContext(DbContextOptions<TakwinFCDbContext> options) : base(options)
    {
    }

    // Core Entities
    public DbSet<Academy> Academies => Set<Academy>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<BranchFacility> BranchFacilities => Set<BranchFacility>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<PlayerGuardian> PlayerGuardians => Set<PlayerGuardian>();
    public DbSet<Coach> Coaches => Set<Coach>();
    public DbSet<TeamPlayer> TeamPlayers => Set<TeamPlayer>();
    public DbSet<TeamCoach> TeamCoaches => Set<TeamCoach>();

    // Training & Attendance
    public DbSet<TrainingSession> TrainingSessions => Set<TrainingSession>();
    public DbSet<SessionAttendance> SessionAttendances => Set<SessionAttendance>();
    public DbSet<SessionTemplate> SessionTemplates => Set<SessionTemplate>();

    // Match Management
    public DbSet<Match> Matches => Set<Match>();
    public DbSet<MatchSquad> MatchSquads => Set<MatchSquad>();
    public DbSet<MatchEvent> MatchEvents => Set<MatchEvent>();

    // Performance Evaluation
    public DbSet<EvaluationCriteria> EvaluationCriteria => Set<EvaluationCriteria>();
    public DbSet<PlayerEvaluation> PlayerEvaluations => Set<PlayerEvaluation>();
    public DbSet<EvaluationScore> EvaluationScores => Set<EvaluationScore>();
    public DbSet<DevelopmentPlan> DevelopmentPlans => Set<DevelopmentPlan>();

    // Financial Management
    public DbSet<FeePlan> FeePlans => Set<FeePlan>();
    public DbSet<PlayerFee> PlayerFees => Set<PlayerFee>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceLineItem> InvoiceLineItems => Set<InvoiceLineItem>();
    public DbSet<Payment> Payments => Set<Payment>();

    // Communication
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<AnnouncementView> AnnouncementViews => Set<AnnouncementView>();
    public DbSet<Message> Messages => Set<Message>();

    // Documents & System
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<SubscriptionInvoice> SubscriptionInvoices => Set<SubscriptionInvoice>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Rename Identity tables
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.ToTable("Users");
        });

        builder.Entity<ApplicationRole>(entity =>
        {
            entity.ToTable("Roles");
        });

        builder.Entity<IdentityUserRole<string>>(entity =>
        {
            entity.ToTable("UserRoles");
        });

        builder.Entity<IdentityUserClaim<string>>(entity =>
        {
            entity.ToTable("UserClaims");
        });

        builder.Entity<IdentityUserLogin<string>>(entity =>
        {
            entity.ToTable("UserLogins");
        });

        builder.Entity<IdentityRoleClaim<string>>(entity =>
        {
            entity.ToTable("RoleClaims");
        });

        builder.Entity<IdentityUserToken<string>>(entity =>
        {
            entity.ToTable("UserTokens");
        });

        // ApplicationUser configurations
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.HasOne(u => u.Academy)
                .WithMany(a => a.Users)
                .HasForeignKey(u => u.AcademyId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(u => u.Player)
                .WithOne(p => p.User)
                .HasForeignKey<Player>(p => p.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(u => u.Coach)
                .WithOne(c => c.User)
                .HasForeignKey<Coach>(c => c.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.Property(u => u.FirstName).HasMaxLength(100);
            entity.Property(u => u.LastName).HasMaxLength(100);
            entity.Property(u => u.PasswordHistory).HasColumnType("nvarchar(max)");
            entity.Property(u => u.PasswordResetToken).HasColumnType("nvarchar(500)");
            entity.Property(u => u.PasswordResetTokenExpiry).HasColumnType("datetime2");
        });

        // Academy configurations
        builder.Entity<Academy>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.LogoUrl).HasMaxLength(500);


            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.Email);
        });

        // Branch configurations
        builder.Entity<Branch>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Address).HasMaxLength(500);

            entity.HasOne(b => b.Academy)
                .WithMany(a => a.Branches)
                .HasForeignKey(b => b.AcademyId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => new { e.AcademyId, e.Name });
        });

        // Branch Facility configurations
        builder.Entity<BranchFacility>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.HasOne(x => x.Branch)
                  .WithMany(x => x.Facilities)
                  .HasForeignKey(x => x.BranchId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Team configurations
        builder.Entity<Team>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.AgeCategory).HasMaxLength(50);
            entity.Property(e => e.Gender).HasMaxLength(20);
            entity.Property(e => e.Season).HasMaxLength(50);

            // New property configurations
            entity.Property(e => e.Level).IsRequired().HasMaxLength(20);
            entity.Property(e => e.MaxCapacity).IsRequired();
            entity.Property(e => e.CurrentPlayers).IsRequired().HasDefaultValue(0);
            entity.Property(e => e.Formation).HasMaxLength(20);
            entity.Property(e => e.KitColor).HasMaxLength(7);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("active");
            entity.Property(e => e.ImageUrl).HasMaxLength(500);

            // Check constraints
            entity.ToTable(t => t.HasCheckConstraint("CK_Team_Level", "[Level] IN ('beginner', 'intermediate', 'advanced')"));
            entity.ToTable(t => t.HasCheckConstraint("CK_Team_Status", "[Status] IN ('active', 'inactive')"));
            entity.ToTable(t => t.HasCheckConstraint("CK_Team_MaxCapacity", "[MaxCapacity] >= 10 AND [MaxCapacity] <= 30"));
            entity.ToTable(t => t.HasCheckConstraint("CK_Team_CurrentPlayers", "[CurrentPlayers] >= 0 AND [CurrentPlayers] <= [MaxCapacity]"));

            entity.HasOne(t => t.Academy)
                .WithMany(a => a.Teams)
                .HasForeignKey(t => t.AcademyId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(t => t.Branch)
                .WithMany(b => b.Teams)
                .HasForeignKey(t => t.BranchId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(t => t.Coach)
                .WithMany()
                .HasForeignKey(t => t.CoachId)
                .OnDelete(DeleteBehavior.SetNull);

            // Unique constraint for team name within academy and branch
            entity.HasIndex(e => new { e.AcademyId, e.BranchId, e.Name }).IsUnique();

            // Additional indexes for performance
            entity.HasIndex(e => e.CoachId);
            entity.HasIndex(e => e.Level);
            entity.HasIndex(e => e.Season);
        });

        // Player configurations
        builder.Entity<Player>(entity =>
        {
            entity.HasKey(e => e.Id);

            // Personal Information
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.FirstNameArabic).HasMaxLength(100);
            entity.Property(e => e.LastNameArabic).HasMaxLength(100);
            entity.Property(e => e.FirstNameEnglish).HasMaxLength(100);
            entity.Property(e => e.LastNameEnglish).HasMaxLength(100);
            entity.Property(e => e.DateOfBirth).IsRequired();
            entity.Property(e => e.Nationality).HasMaxLength(100).HasDefaultValue("Egyptian");
            entity.Property(e => e.NationalId).HasMaxLength(50);
            entity.Property(e => e.PreferredLanguage).HasMaxLength(10).HasDefaultValue("ar");

            // Contact Information
            entity.Property(e => e.PlayerMobile).HasMaxLength(50);
            entity.Property(e => e.HomeAddress).HasMaxLength(500);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.District).HasMaxLength(100);

            // Physical Profile
            entity.Property(e => e.Height).HasPrecision(5, 2);
            entity.Property(e => e.Weight).HasPrecision(5, 2);
            entity.Property(e => e.PhotoUrl).HasMaxLength(500);

            // Football Profile
            entity.Property(e => e.PreviousClubs).HasMaxLength(2000);
            entity.Property(e => e.ContractUrl).HasMaxLength(500);

            // Medical Information
            entity.Property(e => e.Allergies).HasMaxLength(1000);
            entity.Property(e => e.ChronicConditions).HasMaxLength(1000);
            entity.Property(e => e.Medications).HasMaxLength(1000);
            entity.Property(e => e.InjuriesHistory).HasMaxLength(2000);
            entity.Property(e => e.MedicalCertificateUrl).HasMaxLength(500);
            entity.Property(e => e.DoctorNotes).HasMaxLength(2000);
            entity.Property(e => e.InsuranceInformation).HasMaxLength(1000);

            // Academic Information
            entity.Property(e => e.SchoolName).HasMaxLength(200);
            entity.Property(e => e.Grade).HasMaxLength(50);
            entity.Property(e => e.AcademicPerformanceNotes).HasMaxLength(1000);

            // Legacy fields
            entity.Property(e => e.Position).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(50);

            // Relationships
            entity.HasOne(p => p.Academy)
                .WithMany(a => a.Players)
                .HasForeignKey(p => p.AcademyId)
                .OnDelete(DeleteBehavior.NoAction);

            // Indexes
            entity.HasIndex(e => e.AcademyId);
            entity.HasIndex(e => new { e.FirstName, e.LastName });
            entity.HasIndex(e => new { e.AcademyId, e.NationalId }).IsUnique()
                .HasFilter("[NationalId] IS NOT NULL");
            entity.HasIndex(e => e.DateOfBirth);
            entity.HasIndex(e => e.PrimaryPosition);
            entity.HasIndex(e => e.RegistrationDate);
        });

        // PlayerGuardian configurations
        builder.Entity<PlayerGuardian>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Relationship).HasMaxLength(50);
            entity.Property(e => e.PhoneNumber).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.IsEmergencyContact).HasDefaultValue(false);

            entity.HasOne(pg => pg.Player)
                .WithMany(p => p.Guardians)
                .HasForeignKey(pg => pg.PlayerId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(pg => pg.User)
                .WithMany(u => u.GuardianOf)
                .HasForeignKey(pg => pg.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => e.PlayerId);
            entity.HasIndex(e => e.Email);
        });

        // Coach configurations
        builder.Entity<Coach>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Specialization).HasMaxLength(100);
            entity.Property(e => e.LicenseType).HasMaxLength(100);

            entity.HasOne(c => c.Academy)
                .WithMany(a => a.Coaches)
                .HasForeignKey(c => c.AcademyId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => e.AcademyId);
            entity.HasIndex(e => e.UserId).IsUnique();
        });

        // TeamPlayer configurations
        builder.Entity<TeamPlayer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Position).HasMaxLength(50);

            entity.HasOne(tp => tp.Team)
                .WithMany(t => t.TeamPlayers)
                .HasForeignKey(tp => tp.TeamId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(tp => tp.Player)
                .WithMany(p => p.TeamPlayers)
                .HasForeignKey(tp => tp.PlayerId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => new { e.TeamId, e.PlayerId }).IsUnique();
        });

        // TeamCoach configurations
        builder.Entity<TeamCoach>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RoleType).HasMaxLength(50);

            entity.HasOne(tc => tc.Team)
                .WithMany(t => t.TeamCoaches)
                .HasForeignKey(tc => tc.TeamId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(tc => tc.Coach)
                .WithMany(c => c.TeamCoaches)
                .HasForeignKey(tc => tc.CoachId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => new { e.TeamId, e.CoachId }).IsUnique();
        });

        // TrainingSession configurations
        builder.Entity<TrainingSession>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(ts => ts.Academy)
                .WithMany(a => a.TrainingSessions)
                .HasForeignKey(ts => ts.AcademyId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(ts => ts.Team)
                .WithMany(t => t.TrainingSessions)
                .HasForeignKey(ts => ts.TeamId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(ts => ts.Coach)
                .WithMany(c => c.TrainingSessions)
                .HasForeignKey(ts => ts.CoachId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(ts => ts.Branch)
                .WithMany(b => b.TrainingSessions)
                .HasForeignKey(ts => ts.BranchId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => new { e.AcademyId, e.SessionDate });
            entity.HasIndex(e => e.TeamId);
        });

        // SessionAttendance configurations
        builder.Entity<SessionAttendance>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.AbsenceReason).HasMaxLength(500);
            entity.Property(e => e.CoachNotes).HasMaxLength(1000);

            entity.HasOne(sa => sa.Session)
                .WithMany(ts => ts.Attendances)
                .HasForeignKey(sa => sa.SessionId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(sa => sa.Player)
                .WithMany(p => p.SessionAttendances)
                .HasForeignKey(sa => sa.PlayerId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => new { e.SessionId, e.PlayerId }).IsUnique();
        });

        // SessionTemplate configurations
        builder.Entity<SessionTemplate>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);

            entity.HasOne(st => st.Academy)
                .WithMany(a => a.SessionTemplates)
                .HasForeignKey(st => st.AcademyId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(st => st.Coach)
                .WithMany(c => c.SessionTemplates)
                .HasForeignKey(st => st.CoachId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // Match configurations
        builder.Entity<Match>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.MatchType).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(m => m.Academy)
                .WithMany(a => a.Matches)
                .HasForeignKey(m => m.AcademyId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(m => m.Team)
                .WithMany(t => t.Matches)
                .HasForeignKey(m => m.TeamId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(m => m.Coach)
                .WithMany(c => c.Matches)
                .HasForeignKey(m => m.CoachId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => new { e.AcademyId, e.MatchDate });
        });

        // MatchSquad configurations
        builder.Entity<MatchSquad>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Position).HasMaxLength(50);
            entity.Property(e => e.PlayerRating).HasPrecision(3, 1);

            entity.HasOne(ms => ms.Match)
                .WithMany(m => m.Squad)
                .HasForeignKey(ms => ms.MatchId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(ms => ms.Player)
                .WithMany(p => p.MatchSquads)
                .HasForeignKey(ms => ms.PlayerId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => new { e.MatchId, e.PlayerId }).IsUnique();
        });

        // MatchEvent configurations
        builder.Entity<MatchEvent>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.EventType).HasMaxLength(50);
            entity.Property(e => e.Notes).HasMaxLength(500);

            entity.HasOne(me => me.Match)
                .WithMany(m => m.Events)
                .HasForeignKey(me => me.MatchId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(me => me.Player)
                .WithMany(p => p.MatchEvents)
                .HasForeignKey(me => me.PlayerId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => e.MatchId);
        });

        // EvaluationCriteria configurations
        builder.Entity<EvaluationCriteria>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);

            entity.HasIndex(e => e.Category);
        });

        // PlayerEvaluation configurations
        builder.Entity<PlayerEvaluation>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.EvaluationType).HasMaxLength(50);
            entity.Property(e => e.OverallRating).HasPrecision(3, 1);
            entity.Property(e => e.StrengthsSummary).HasMaxLength(2000);

            entity.HasOne(pe => pe.Academy)
                .WithMany(a => a.PlayerEvaluations)
                .HasForeignKey(pe => pe.AcademyId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(pe => pe.Player)
                .WithMany(p => p.Evaluations)
                .HasForeignKey(pe => pe.PlayerId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(pe => pe.Evaluator)
                .WithMany(u => u.EvaluationsGiven)
                .HasForeignKey(pe => pe.EvaluatorId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => new { e.PlayerId, e.EvaluationDate });
        });

        // EvaluationScore configurations
        builder.Entity<EvaluationScore>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Score).HasPrecision(5, 2);
            entity.Property(e => e.Notes).HasMaxLength(500);

            entity.HasOne(es => es.Evaluation)
                .WithMany(pe => pe.Scores)
                .HasForeignKey(es => es.EvaluationId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(es => es.Criterion)
                .WithMany(ec => ec.EvaluationScores)
                .HasForeignKey(es => es.CriterionId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => new { e.EvaluationId, e.CriterionId }).IsUnique();
        });

        // DevelopmentPlan configurations
        builder.Entity<DevelopmentPlan>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Goals).HasMaxLength(2000);
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(dp => dp.Player)
                .WithMany(p => p.DevelopmentPlans)
                .HasForeignKey(dp => dp.PlayerId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(dp => dp.Coach)
                .WithMany(c => c.DevelopmentPlans)
                .HasForeignKey(dp => dp.CoachId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => e.PlayerId);
        });

        // FeePlan configurations
        builder.Entity<FeePlan>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PlanName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.FeeType).HasMaxLength(50);
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.Property(e => e.PaymentFrequency).HasMaxLength(50);

            entity.HasOne(fp => fp.Academy)
                .WithMany(a => a.FeePlans)
                .HasForeignKey(fp => fp.AcademyId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => e.AcademyId);
        });

        // PlayerFee configurations
        builder.Entity<PlayerFee>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CustomAmount).HasPrecision(18, 2);

            entity.HasOne(pf => pf.Player)
                .WithMany(p => p.PlayerFees)
                .HasForeignKey(pf => pf.PlayerId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(pf => pf.FeePlan)
                .WithMany(fp => fp.PlayerFees)
                .HasForeignKey(pf => pf.FeePlanId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => new { e.PlayerId, e.FeePlanId });
        });

        // Invoice configurations
        builder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.InvoiceNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
            entity.Property(e => e.AmountPaid).HasPrecision(18, 2);
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(i => i.Academy)
                .WithMany(a => a.Invoices)
                .HasForeignKey(i => i.AcademyId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(i => i.Player)
                .WithMany(p => p.Invoices)
                .HasForeignKey(i => i.PlayerId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => e.InvoiceNumber).IsUnique();
            entity.HasIndex(e => new { e.AcademyId, e.InvoiceDate });
            entity.HasIndex(e => e.PlayerId);
        });

        // InvoiceLineItem configurations
        builder.Entity<InvoiceLineItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
            entity.Property(e => e.Total).HasPrecision(18, 2);

            entity.HasOne(ili => ili.Invoice)
                .WithMany(i => i.LineItems)
                .HasForeignKey(ili => ili.InvoiceId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => e.InvoiceId);
        });

        // Payment configurations
        builder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ReceiptNumber).HasMaxLength(50);
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.Property(e => e.PaymentMethod).HasMaxLength(50);

            entity.HasOne(p => p.Academy)
                .WithMany(a => a.Payments)
                .HasForeignKey(p => p.AcademyId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(p => p.Invoice)
                .WithMany(i => i.Payments)
                .HasForeignKey(p => p.InvoiceId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(p => p.RecordedBy)
                .WithMany(u => u.PaymentsRecorded)
                .HasForeignKey(p => p.RecordedById)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => e.ReceiptNumber);
            entity.HasIndex(e => new { e.AcademyId, e.PaymentDate });
        });

        // Notification configurations
        builder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Type).HasMaxLength(50);
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.Message).HasMaxLength(1000);

            entity.HasOne(n => n.Academy)
                .WithMany(a => a.Notifications)
                .HasForeignKey(n => n.AcademyId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => new { e.UserId, e.IsRead });
        });

        // Announcement configurations
        builder.Entity<Announcement>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Content).HasMaxLength(5000);
            entity.Property(e => e.Priority).HasMaxLength(20);
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(a => a.Academy)
                .WithMany(ac => ac.Announcements)
                .HasForeignKey(a => a.AcademyId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(a => a.CreatedByUser)
                .WithMany(u => u.AnnouncementsCreated)
                .HasForeignKey(a => a.CreatedById)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => new { e.AcademyId, e.PublishDate });
        });

        // AnnouncementView configurations
        builder.Entity<AnnouncementView>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(av => av.Announcement)
                .WithMany(a => a.Views)
                .HasForeignKey(av => av.AnnouncementId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(av => av.User)
                .WithMany(u => u.AnnouncementViews)
                .HasForeignKey(av => av.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => new { e.AnnouncementId, e.UserId }).IsUnique();
        });

        // Message configurations
        builder.Entity<Message>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Subject).HasMaxLength(200);
            entity.Property(e => e.Body).HasMaxLength(5000);

            entity.HasOne(m => m.Academy)
                .WithMany(a => a.Messages)
                .HasForeignKey(m => m.AcademyId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(m => m.Sender)
                .WithMany(u => u.MessagesSent)
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(m => m.Recipient)
                .WithMany(u => u.MessagesReceived)
                .HasForeignKey(m => m.RecipientId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => new { e.RecipientId, e.IsRead });
            entity.HasIndex(e => e.SenderId);
        });

        // Document configurations
        builder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FileName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.FilePath).HasMaxLength(1000);
            entity.Property(e => e.DocumentType).HasMaxLength(50);

            entity.HasOne(d => d.Academy)
                .WithMany(a => a.Documents)
                .HasForeignKey(d => d.AcademyId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(d => d.UploadedBy)
                .WithMany(u => u.DocumentsUploaded)
                .HasForeignKey(d => d.UploadedById)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(d => d.Player)
                .WithMany(p => p.Documents)
                .HasForeignKey(d => d.PlayerId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.AcademyId);
            entity.HasIndex(e => e.PlayerId);
            entity.HasIndex(e => new { e.PlayerId, e.DocumentTypeEnum });
        });

        // SubscriptionPlan configurations
        builder.Entity<SubscriptionPlan>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Price).HasPrecision(18, 2);
            entity.Property(e => e.PriceYearly).HasPrecision(18, 2);

            entity.HasIndex(e => e.Name);
        });

        builder.Entity<Academy>()
               .HasOne(a => a.Subscription)
               .WithOne(s => s.Academy)
               .HasForeignKey<Subscription>(s => s.AcademyId)
               .OnDelete(DeleteBehavior.Cascade);


    // AuditLog configurations
    builder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Action).HasMaxLength(50);
            entity.Property(e => e.EntityType).HasMaxLength(100);

            entity.HasOne(al => al.Academy)
                .WithMany(a => a.AuditLogs)
                .HasForeignKey(al => al.AcademyId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(al => al.User)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(al => al.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => new { e.AcademyId, e.Timestamp });
            entity.HasIndex(e => e.EntityType);
        });

        // SystemSetting configurations
        builder.Entity<SystemSetting>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.SettingKey).IsRequired().HasMaxLength(100);
            entity.Property(e => e.SettingValue).HasMaxLength(1000);
            entity.Property(e => e.Category).HasMaxLength(50);

            entity.HasIndex(e => e.SettingKey).IsUnique();
        });
    }
}
