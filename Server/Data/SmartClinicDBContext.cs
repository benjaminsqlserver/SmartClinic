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
            this.OnModelBuilding(builder);
        }

        public DbSet<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp> HepzibenApps { get; set; }
        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Conventions.Add(_ => new BlankTriggerAddingConvention());
        }
    }
}