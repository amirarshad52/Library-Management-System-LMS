using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DAL.DB;

public partial class LmsDbContext : DbContext
{
    public LmsDbContext(DbContextOptions<LmsDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AdminProfile> AdminProfiles { get; set; }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<BookCopy> BookCopies { get; set; }

    public virtual DbSet<EmailNotification> EmailNotifications { get; set; }

    public virtual DbSet<Library> Libraries { get; set; }

    public virtual DbSet<Loan> Loans { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<StaffProfile> StaffProfiles { get; set; }

    public virtual DbSet<StudentProfile> StudentProfiles { get; set; }

    public virtual DbSet<UserAccount> UserAccounts { get; set; }

    public virtual DbSet<UserAccountAuditLog> UserAccountAuditLogs { get; set; }

    public virtual DbSet<UserLibraryTransferLog> UserLibraryTransferLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AdminProfile>(entity =>
        {
            entity.HasKey(e => e.AdminId).HasName("PK__AdminPro__719FE488C5F8A609");

            entity.HasIndex(e => e.UserId, "UX_AdminProfiles_UserId").IsUnique();

            entity.HasOne(d => d.Library).WithMany(p => p.AdminProfiles)
                .HasForeignKey(d => d.LibraryId)
                .HasConstraintName("FK_AdminProfiles_Libraries");

            entity.HasOne(d => d.User).WithOne(p => p.AdminProfile)
                .HasForeignKey<AdminProfile>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AdminProfiles_UserAccounts");
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.BookId).HasName("PK__Books__3DE0C207E6F896CD");

            entity.HasIndex(e => e.Isbn, "UX_Books_ISBN")
                .IsUnique()
                .HasFilter("([ISBN] IS NOT NULL)");

            entity.Property(e => e.Author).HasMaxLength(150);
            entity.Property(e => e.CoverImagePath).HasMaxLength(500);
            entity.Property(e => e.Isbn)
                .HasMaxLength(20)
                .HasColumnName("ISBN");
            entity.Property(e => e.Publisher).HasMaxLength(150);
            entity.Property(e => e.Title).HasMaxLength(255);
        });

        modelBuilder.Entity<BookCopy>(entity =>
        {
            entity.HasKey(e => e.CopyId).HasName("PK__BookCopi__C26CCCC557D424B1");

            entity.HasIndex(e => e.CopyCode, "UX_BookCopies_CopyCode").IsUnique();

            entity.Property(e => e.CopyCode).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(30);

            entity.HasOne(d => d.Book).WithMany(p => p.BookCopies)
                .HasForeignKey(d => d.BookId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BookCopies_Books");

            entity.HasOne(d => d.Library).WithMany(p => p.BookCopies)
                .HasForeignKey(d => d.LibraryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BookCopies_Libraries");
        });

        modelBuilder.Entity<EmailNotification>(entity =>
        {
            entity.HasKey(e => e.NotificationId).HasName("PK__EmailNot__20CF2E12B6D271D4");

            entity.HasIndex(e => new { e.LoanId, e.NotificationType }, "UX_EmailNotifications_Loan_Type").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_EmailNotifications_CreatedAt");
            entity.Property(e => e.ErrorMessage).HasMaxLength(2000);
            entity.Property(e => e.NotificationType).HasMaxLength(30);
            entity.Property(e => e.RecipientEmail).HasMaxLength(256);
            entity.Property(e => e.SentAt).HasPrecision(0);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending", "DF_EmailNotifications_Status");

            entity.HasOne(d => d.Loan).WithMany(p => p.EmailNotifications)
                .HasForeignKey(d => d.LoanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmailNotifications_Loans");
        });

        modelBuilder.Entity<Library>(entity =>
        {
            entity.HasKey(e => e.LibraryId).HasName("PK__Librarie__A136475F1D5858BC");

            entity.Property(e => e.LibraryName).HasMaxLength(150);
            entity.Property(e => e.Location).HasMaxLength(255);
        });

        modelBuilder.Entity<Loan>(entity =>
        {
            entity.HasKey(e => e.LoanId).HasName("PK__Loans__4F5AD4570261793C");

            entity.HasIndex(e => e.StudentId, "IX_Loans_ActiveStudent").HasFilter("([ReturnDate] IS NULL)");

            entity.HasIndex(e => e.CopyId, "UX_Loans_ActiveCopy")
                .IsUnique()
                .HasFilter("([ReturnDate] IS NULL)");

            entity.Property(e => e.IssueDate).HasPrecision(0);
            entity.Property(e => e.ReturnDate).HasPrecision(0);

            entity.HasOne(d => d.Copy).WithOne(p => p.Loan)
                .HasForeignKey<Loan>(d => d.CopyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Loans_BookCopies");

            entity.HasOne(d => d.IssuedByStaff).WithMany(p => p.LoanIssuedByStaffs)
                .HasForeignKey(d => d.IssuedByStaffId)
                .HasConstraintName("FK_Loans_IssuedByStaff");

            entity.HasOne(d => d.IssuedByUser).WithMany(p => p.LoanIssuedByUsers)
                .HasForeignKey(d => d.IssuedByUserId)
                .HasConstraintName("FK_Loans_IssuedByUser");

            entity.HasOne(d => d.ReturnedByStaff).WithMany(p => p.LoanReturnedByStaffs)
                .HasForeignKey(d => d.ReturnedByStaffId)
                .HasConstraintName("FK_Loans_ReturnedByStaff");

            entity.HasOne(d => d.ReturnedByUser).WithMany(p => p.LoanReturnedByUsers)
                .HasForeignKey(d => d.ReturnedByUserId)
                .HasConstraintName("FK_Loans_ReturnedByUser");

            entity.HasOne(d => d.Student).WithMany(p => p.Loans)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Loans_StudentProfiles");
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(e => e.MessageId).HasName("PK__Messages__C87C0C9CDCC0F11F");

            entity.HasIndex(e => new { e.RecipientUserId, e.SentAt }, "IX_Messages_Recipient");

            entity.HasIndex(e => new { e.SenderUserId, e.SentAt }, "IX_Messages_Sender");

            entity.Property(e => e.MessageText).HasMaxLength(4000);
            entity.Property(e => e.ReadAt).HasPrecision(0);
            entity.Property(e => e.SentAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Messages_SentAt");

            entity.HasOne(d => d.RecipientUser).WithMany(p => p.MessageRecipientUsers)
                .HasForeignKey(d => d.RecipientUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Messages_Recipient");

            entity.HasOne(d => d.SenderUser).WithMany(p => p.MessageSenderUsers)
                .HasForeignKey(d => d.SenderUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Messages_Sender");
        });

        modelBuilder.Entity<StaffProfile>(entity =>
        {
            entity.HasKey(e => e.StaffId).HasName("PK__StaffPro__96D4AB177FF0EEF0");

            entity.HasIndex(e => e.UserId, "UX_StaffProfiles_UserId").IsUnique();

            entity.HasOne(d => d.Library).WithMany(p => p.StaffProfiles)
                .HasForeignKey(d => d.LibraryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StaffProfiles_Libraries");

            entity.HasOne(d => d.User).WithOne(p => p.StaffProfile)
                .HasForeignKey<StaffProfile>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StaffProfiles_UserAccounts");
        });

        modelBuilder.Entity<StudentProfile>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__StudentP__32C52B99203B3B30");

            entity.HasIndex(e => e.UniversityEmail, "UX_StudentProfiles_UniversityEmail").IsUnique();

            entity.HasIndex(e => e.UserId, "UX_StudentProfiles_UserId")
                .IsUnique()
                .HasFilter("([UserId] IS NOT NULL)");

            entity.Property(e => e.StudentName).HasMaxLength(150);
            entity.Property(e => e.UniversityEmail).HasMaxLength(256);

            entity.HasOne(d => d.User).WithOne(p => p.StudentProfile)
                .HasForeignKey<StudentProfile>(d => d.UserId)
                .HasConstraintName("FK_StudentProfiles_UserAccounts");
        });

        modelBuilder.Entity<UserAccount>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__UserAcco__1788CC4C2C0A7F3D");

            entity.HasIndex(e => e.Email, "UX_UserAccounts_Email").IsUnique();

            entity.HasIndex(e => e.GoogleSubject, "UX_UserAccounts_GoogleSubject")
                .IsUnique()
                .HasFilter("([GoogleSubject] IS NOT NULL)");

            entity.HasIndex(e => e.IsMainAdmin, "UX_UserAccounts_MainAdmin")
                .IsUnique()
                .HasFilter("([IsMainAdmin]=(1))");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_UserAccounts_CreatedAt");
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.FullName).HasMaxLength(150);
            entity.Property(e => e.GoogleSubject).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_UserAccounts_IsActive");
            entity.Property(e => e.Role).HasMaxLength(20);
        });

        modelBuilder.Entity<UserAccountAuditLog>(entity =>
        {
            entity.HasKey(e => e.AuditId).HasName("PK__UserAcco__A17F239837228FAA");

            entity.HasIndex(e => e.PerformedByUserId, "IX_AuditLogs_PerformedByUser");

            entity.HasIndex(e => e.TargetUserId, "IX_AuditLogs_TargetUser");

            entity.Property(e => e.Action).HasMaxLength(30);
            entity.Property(e => e.ChangedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_AuditLogs_ChangedAt");
            entity.Property(e => e.NewRole).HasMaxLength(20);
            entity.Property(e => e.OldRole).HasMaxLength(20);

            entity.HasOne(d => d.PerformedByUser).WithMany(p => p.UserAccountAuditLogPerformedByUsers)
                .HasForeignKey(d => d.PerformedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AuditLogs_PerformedByUser");

            entity.HasOne(d => d.TargetUser).WithMany(p => p.UserAccountAuditLogTargetUsers)
                .HasForeignKey(d => d.TargetUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AuditLogs_TargetUser");
        });

        modelBuilder.Entity<UserLibraryTransferLog>(entity =>
        {
            entity.HasKey(e => e.TransferId).HasName("PK__UserLibr__954900912E3EB7EB");

            entity.HasIndex(e => new { e.TargetUserId, e.TransferredAt }, "IX_Transfer_TargetUser");

            entity.Property(e => e.Reason).HasMaxLength(500);
            entity.Property(e => e.TransferredAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_UserLibraryTransferLogs_TransferredAt");

            entity.HasOne(d => d.NewLibrary).WithMany(p => p.UserLibraryTransferLogNewLibraries)
                .HasForeignKey(d => d.NewLibraryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transfer_NewLibrary");

            entity.HasOne(d => d.OldLibrary).WithMany(p => p.UserLibraryTransferLogOldLibraries)
                .HasForeignKey(d => d.OldLibraryId)
                .HasConstraintName("FK_Transfer_OldLibrary");

            entity.HasOne(d => d.PerformedByUser).WithMany(p => p.UserLibraryTransferLogPerformedByUsers)
                .HasForeignKey(d => d.PerformedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transfer_PerformedBy");

            entity.HasOne(d => d.TargetUser).WithMany(p => p.UserLibraryTransferLogTargetUsers)
                .HasForeignKey(d => d.TargetUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transfer_TargetUser");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
