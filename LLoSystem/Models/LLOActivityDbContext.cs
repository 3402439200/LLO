using Microsoft.EntityFrameworkCore;

namespace LLoSystem.Models;

public class LLOActivityDbContext(DbContextOptions<LLOActivityDbContext> options) : DbContext(options)
{
    public DbSet<活动总系统> 活动总系统 { get; set; } = null!;
    public DbSet<地区> 地区 { get; set; } = null!;
    public DbSet<主办方> 主办方 { get; set; } = null!;
    public DbSet<LLO活动> LLO活动 { get; set; } = null!;
    public DbSet<参与者> 参与者 { get; set; } = null!;
    public DbSet<查看记录> 查看记录 { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<活动总系统>(entity =>
        {
            entity.HasKey(e => e.SystemId);
            entity.Property(e => e.SystemName).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(200);
        });

        modelBuilder.Entity<地区>(entity =>
        {
            entity.HasKey(e => e.RegionId);
            entity.Property(e => e.RegionName).IsRequired().HasMaxLength(30);
            entity.Property(e => e.RegionDesc).HasMaxLength(100);
            entity.HasOne(e => e.活动总系统)
                  .WithMany(s => s.地区s)
                  .HasForeignKey(e => e.SystemId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<主办方>(entity =>
        {
            entity.HasKey(e => e.SponsorId);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Position).HasMaxLength(30);
            entity.Property(e => e.ContactAddress).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
            entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(256);
            entity.HasOne(e => e.地区)
                  .WithMany(r => r.主办方s)
                  .HasForeignKey(e => e.RegionId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LLO活动>(entity =>
        {
            entity.HasKey(e => e.ActivityId);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.TicketPrice).HasMaxLength(10);
            entity.HasOne(e => e.地区)
                  .WithMany(r => r.LLO活动s)
                  .HasForeignKey(e => e.RegionId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.主办方)
                  .WithMany(s => s.LLO活动s)
                  .HasForeignKey(e => e.SponsorId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<参与者>(entity =>
        {
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.UserName).IsRequired().HasMaxLength(30);
            entity.Property(e => e.ContactInfo).HasMaxLength(50);
            entity.Property(e => e.Role).HasMaxLength(20);
        });

        modelBuilder.Entity<查看记录>(entity =>
        {
            entity.HasKey(e => e.ViewId);
            entity.HasOne(e => e.LLO活动)
                  .WithMany(a => a.查看记录s)
                  .HasForeignKey(e => e.ActivityId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.参与者)
                  .WithMany(p => p.查看记录s)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
