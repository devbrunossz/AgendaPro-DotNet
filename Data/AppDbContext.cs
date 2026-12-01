using AgendamentoServicos.Models;
using Microsoft.EntityFrameworkCore;

namespace AgendamentoServicos.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<User> Users => Set<User>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.User).WithMany(u => u.Appointments)
            .HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Service).WithMany(s => s.Appointments)
            .HasForeignKey(a => a.ServiceId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Service>().Property(s => s.Price).HasPrecision(10, 2);
    }
}
