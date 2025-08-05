using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace SiteTester.Models
{
    public partial class SiteTesterContext : DbContext
    {
        public SiteTesterContext()
        {
        }

        public SiteTesterContext(DbContextOptions<SiteTesterContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Site> Sites { get; set; } = null!;
        public virtual DbSet<Test> Tests { get; set; } = null!;
        public virtual DbSet<TestResult> TestResults { get; set; } = null!;
        public virtual DbSet<User> Users { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Server=JASSER\\SQLEXPRESS;Database=SiteTester;Trusted_Connection=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Site>(entity =>
            {
                entity.Property(e => e.ConnectionSting).IsUnicode(false);

                entity.Property(e => e.Description).IsUnicode(false);

                entity.Property(e => e.KeyWord)
                    .IsUnicode(false)
                    .HasColumnName("Key word");

                entity.Property(e => e.SiteUrl)
                    .IsUnicode(false)
                    .HasColumnName("SiteURL");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Sites)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_Sites_User");
            });

            modelBuilder.Entity<Test>(entity =>
            {
                entity.ToTable("Test");

                entity.Property(e => e.Notes)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.TestDateTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TestResult>(entity =>
            {
                entity.HasKey(e => e.TestReultId);

                entity.ToTable("TestResult");

                entity.Property(e => e.Description)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .HasMaxLength(150)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("User");

                entity.Property(e => e.Email)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.Iv)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("IV");

                entity.Property(e => e.Key)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.Name)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.Password)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.Phone)
                    .HasMaxLength(150)
                    .IsUnicode(false);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
