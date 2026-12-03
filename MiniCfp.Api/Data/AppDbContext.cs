using Microsoft.EntityFrameworkCore;
using MiniCfp.Api.Models;

namespace MiniCfp.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Talk> Talks => Set<Talk>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Event>(e =>
        {
            e.ToTable("events");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(120).IsRequired();
            e.Property(x => x.EventDate).HasColumnName("event_date").IsRequired();
            e.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();

            e.HasData(
                new Event { Id = 1, Name = ".NET Community Day", EventDate = new DateOnly(2026, 11, 14), IsActive = true },
                new Event { Id = 2, Name = "Azure Meetup São Paulo", EventDate = new DateOnly(2026, 11, 28), IsActive = true },
                new Event { Id = 3, Name = "Blazor Conf Brasil", EventDate = new DateOnly(2026, 12, 12), IsActive = true });
        });

        modelBuilder.Entity<Talk>(t =>
        {
            t.ToTable("talks");
            t.HasKey(x => x.Id);
            t.Property(x => x.Id).HasColumnName("id");
            t.Property(x => x.Title).HasColumnName("title").HasMaxLength(160).IsRequired();
            t.Property(x => x.SpeakerName).HasColumnName("speaker_name").HasMaxLength(120).IsRequired();
            t.Property(x => x.Status).HasColumnName("status")
                .HasConversion<string>().HasMaxLength(20).HasDefaultValue(TalkStatus.Pending).IsRequired();
            t.Property(x => x.EventId).HasColumnName("event_id").IsRequired();
            t.HasOne(x => x.Event).WithMany(x => x.Talks)
                .HasForeignKey(x => x.EventId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
