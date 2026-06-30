using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using SmartClinic.Server.Models.SmartClinicDB;

namespace SmartClinic.Server.Data
{
    public partial class SmartClinicDBContext : DbContext
    {
        public SmartClinicDBContext()
        {
        }

        public SmartClinicDBContext(DbContextOptions<SmartClinicDBContext> options) : base(options)
        {
        }

        partial void OnModelBuilding(ModelBuilder builder);

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.Patient>()
              .HasOne(i => i.BloodGroup)
              .WithMany(i => i.Patients)
              .HasForeignKey(i => i.BloodGroupId)
              .HasPrincipalKey(i => i.BloodGroupId);

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.Patient>()
              .HasOne(i => i.Country)
              .WithMany(i => i.Patients)
              .HasForeignKey(i => i.CountryId)
              .HasPrincipalKey(i => i.CountryId);

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.Patient>()
              .HasOne(i => i.EmergencyContactRelationship)
              .WithMany(i => i.Patients)
              .HasForeignKey(i => i.EmergencyContactRelationshipId)
              .HasPrincipalKey(i => i.EmergencyContactRelationshipId);

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.Patient>()
              .HasOne(i => i.Gender)
              .WithMany(i => i.Patients)
              .HasForeignKey(i => i.GenderId)
              .HasPrincipalKey(i => i.GenderId);

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.Patient>()
              .HasOne(i => i.Genotype)
              .WithMany(i => i.Patients)
              .HasForeignKey(i => i.GenotypeId)
              .HasPrincipalKey(i => i.GenotypeId);

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.Patient>()
              .HasOne(i => i.InsuranceProvider)
              .WithMany(i => i.Patients)
              .HasForeignKey(i => i.InsuranceProviderId)
              .HasPrincipalKey(i => i.InsuranceProviderId);

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.Patient>()
              .HasOne(i => i.MaritalStatus)
              .WithMany(i => i.Patients)
              .HasForeignKey(i => i.MaritalStatusId)
              .HasPrincipalKey(i => i.MaritalStatusId);

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.Patient>()
              .HasOne(i => i.Occupation)
              .WithMany(i => i.Patients)
              .HasForeignKey(i => i.OccupationId)
              .HasPrincipalKey(i => i.OccupationId);

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.Patient>()
              .HasOne(i => i.State)
              .WithMany(i => i.Patients)
              .HasForeignKey(i => i.StateId)
              .HasPrincipalKey(i => i.StateId);

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.State>()
              .HasOne(i => i.Country)
              .WithMany(i => i.States)
              .HasForeignKey(i => i.CountryId)
              .HasPrincipalKey(i => i.CountryId);

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.BloodGroup>()
              .Property(p => p.IsActive)
              .HasDefaultValueSql(@"((1))");

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.Country>()
              .Property(p => p.IsActive)
              .HasDefaultValueSql(@"((1))");

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship>()
              .Property(p => p.IsActive)
              .HasDefaultValueSql(@"((1))");

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.Genotype>()
              .Property(p => p.IsActive)
              .HasDefaultValueSql(@"((1))");

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.Gender>()
              .Property(p => p.IsActive)
              .HasDefaultValueSql(@"((1))");

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider>()
              .Property(p => p.IsActive)
              .HasDefaultValueSql(@"((1))");

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus>()
              .Property(p => p.IsActive)
              .HasDefaultValueSql(@"((1))");

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.Occupation>()
              .Property(p => p.IsActive)
              .HasDefaultValueSql(@"((1))");

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.Patient>()
              .Property(p => p.HasInsurance)
              .HasDefaultValueSql(@"((0))");

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.Patient>()
              .Property(p => p.CreatedAt)
              .HasDefaultValueSql(@"(sysutcdatetime())");

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.Patient>()
              .Property(p => p.IsDeleted)
              .HasDefaultValueSql(@"((0))");

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.State>()
              .Property(p => p.IsActive)
              .HasDefaultValueSql(@"((1))");

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.Patient>()
              .Property(p => p.CreatedAt)
              .HasColumnType("datetime2(3)");

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.Patient>()
              .Property(p => p.ModifiedAt)
              .HasColumnType("datetime2(3)");

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.Patient>()
              .Property(p => p.DeletedAt)
              .HasColumnType("datetime2(3)");

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.Patient>()
              .Property(p => p.CreatedAt)
              .HasPrecision(3);

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.Patient>()
              .Property(p => p.ModifiedAt)
              .HasPrecision(3);

            builder.Entity<SmartClinic.Server.Models.SmartClinicDB.Patient>()
              .Property(p => p.DeletedAt)
              .HasPrecision(3);
            this.OnModelBuilding(builder);
        }

        public DbSet<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp> HepzibenApps { get; set; }

        public DbSet<SmartClinic.Server.Models.SmartClinicDB.BloodGroup> BloodGroups { get; set; }

        public DbSet<SmartClinic.Server.Models.SmartClinicDB.Country> Countries { get; set; }

        public DbSet<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship> EmergencyContactRelationships { get; set; }

        public DbSet<SmartClinic.Server.Models.SmartClinicDB.Genotype> Genotypes { get; set; }

        public DbSet<SmartClinic.Server.Models.SmartClinicDB.Gender> Genders { get; set; }

        public DbSet<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider> InsuranceProviders { get; set; }

        public DbSet<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus> MaritalStatuses { get; set; }

        public DbSet<SmartClinic.Server.Models.SmartClinicDB.Occupation> Occupations { get; set; }

        public DbSet<SmartClinic.Server.Models.SmartClinicDB.Patient> Patients { get; set; }

        public DbSet<SmartClinic.Server.Models.SmartClinicDB.State> States { get; set; }
        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Conventions.Add(_ => new BlankTriggerAddingConvention());
        }
    }
}