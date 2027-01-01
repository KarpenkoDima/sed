using Microsoft.EntityFrameworkCore;
using Sed.Domain.Documents;

namespace Sed.Infrastructure.Persistence;

public class SedDbContext(DbContextOptions<SedDbContext> options):DbContext(options)
{
   public DbSet<Document> Documents => Set<Document>();

   protected override void OnModelCreating(ModelBuilder modelBuilder)
   {
	modelBuilder.Entity<Document>(e =>
	{
	   e.ToTable("document");
	   e.HasKey(x => x.Id);
	   e.Property(x => x.Title).HasMaxLength(300).IsRequired();
	   e.Property(x => x.CreatedBy).HasMaxLength(320).IsRequired();
	   e.Property(x => x.Kind).HasConversion<string>().HasMaxLength(20);
	   e.Property(x => x.OriginalFileName).HasMaxLength(260).IsRequired();
	   e.Property(x => x.ContentType).HasMaxLength(100).IsRequired();
	   e.Property(x => x.StorageKey).HasMaxLength(64).IsRequired();
	});
   }
}
