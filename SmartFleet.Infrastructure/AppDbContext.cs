using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartFleet.Domain;

namespace SmartFleet.Infrastructure;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Claim> Claims => Set<Claim>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Claim>()
            .Property(c => c.EstimatedCost)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Claim>().HasData(
            new Claim { Id = 1, VehicleReg = "GP 12 AB CD", Description = "Rear-end collision damage", EstimatedCost = 18500, Status = ClaimStatus.Pending, DateReported = new DateTime(2026, 3, 1) },
            new Claim { Id = 2, VehicleReg = "GP 34 EF GH", Description = "Windscreen replacement", EstimatedCost = 4200, Status = ClaimStatus.Approved, DateReported = new DateTime(2026, 3, 5) },
            new Claim { Id = 3, VehicleReg = "WC 56 IJ KL", Description = "Hail damage — full panel respray", EstimatedCost = 32000, Status = ClaimStatus.Pending, DateReported = new DateTime(2026, 3, 10) },
            new Claim { Id = 4, VehicleReg = "GP 78 MN OP", Description = "Theft of catalytic converter", EstimatedCost = 15800, Status = ClaimStatus.Rejected, DateReported = new DateTime(2026, 3, 14) },
            new Claim { Id = 5, VehicleReg = "GP 90 QR ST", Description = "Side mirror — parking incident", EstimatedCost = 3100, Status = ClaimStatus.Approved, DateReported = new DateTime(2026, 3, 18) },
            new Claim { Id = 6, VehicleReg = "NW 11 UV WX", Description = "Engine fire damage", EstimatedCost = 54000, Status = ClaimStatus.Pending, DateReported = new DateTime(2026, 3, 20) },
            new Claim { Id = 7, VehicleReg = "GP 22 YZ AB", Description = "Pothole — suspension damage", EstimatedCost = 8750, Status = ClaimStatus.Approved, DateReported = new DateTime(2026, 3, 22) }
        );
    }
}