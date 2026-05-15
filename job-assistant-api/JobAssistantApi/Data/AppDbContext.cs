using System.Text.Json;
using JobAssistantApi.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace JobAssistantApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Resume> Resumes => Set<Resume>();
    public DbSet<ResumeAnalysis> ResumeAnalyses => Set<ResumeAnalysis>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // SQLite doesn't have a native array type, so we store List<string> as JSON text.
        // The ValueConverter handles serialization/deserialization automatically.
        var stringListConverter = new ValueConverter<List<string>, string>(
            v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
            v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>()
        );

        var stringListComparer = new ValueComparer<List<string>>(
            (a, b) => a != null && b != null && a.SequenceEqual(b),
            v => v.Aggregate(0, (hash, item) => HashCode.Combine(hash, item.GetHashCode())),
            v => v.ToList()
        );

        var rewrittenSectionsConverter = new ValueConverter<List<RewrittenSection>, string>(
            v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
            v => JsonSerializer.Deserialize<List<RewrittenSection>>(v, (JsonSerializerOptions?)null) ?? new List<RewrittenSection>()
        );

        var rewrittenSectionsComparer = new ValueComparer<List<RewrittenSection>>(
            (a, b) => a != null && b != null && a.Count == b.Count,
            v => v.Count,
            v => v.ToList()
        );

        modelBuilder.Entity<ResumeAnalysis>(entity =>
        {
            entity.Property(a => a.Strengths).HasConversion(stringListConverter, stringListComparer);
            entity.Property(a => a.Weaknesses).HasConversion(stringListConverter, stringListComparer);
            entity.Property(a => a.Suggestions).HasConversion(stringListConverter, stringListComparer);
            entity.Property(a => a.RewrittenSections).HasConversion(rewrittenSectionsConverter, rewrittenSectionsComparer);
        });

        modelBuilder.Entity<RewrittenSection>().HasNoKey();
    }
}
