using EasypayAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EasypayAPI.Data
{
    public class EasypayDbContext : DbContext
    {
        public EasypayDbContext(
            DbContextOptions<EasypayDbContext> options)
            : base(options) { }

        // All 10 Tables
        public DbSet<User> Users { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Payroll> Payrolls { get; set; }
        public DbSet<PayrollPolicy>
            PayrollPolicies
        { get; set; }
        public DbSet<TimeSheet> TimeSheets { get; set; }
        public DbSet<LeaveRequest>
            LeaveRequests
        { get; set; }
        public DbSet<Benefit> Benefits { get; set; }
        public DbSet<Notification>
            Notifications
        { get; set; }
        public DbSet<ComplianceReport>
            ComplianceReports
        { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            // Self relationship in Employees
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Manager)
                .WithMany()
                .HasForeignKey(e => e.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            // LeaveRequest relationship
            modelBuilder.Entity<LeaveRequest>()
                .HasOne(l => l.Employee)
                .WithMany(e => e.LeaveRequests)
                .HasForeignKey(l => l.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // TimeSheet relationship
            modelBuilder.Entity<TimeSheet>()
                .HasOne(t => t.Employee)
                .WithMany(e => e.TimeSheets)
                .HasForeignKey(t => t.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Benefit relationship
            modelBuilder.Entity<Benefit>()
                .HasOne(b => b.Employee)
                .WithMany(e => e.Benefits)
                .HasForeignKey(b => b.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Payroll relationship
            modelBuilder.Entity<Payroll>()
                .HasOne(p => p.Employee)
                .WithMany(e => e.Payrolls)
                .HasForeignKey(p => p.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
