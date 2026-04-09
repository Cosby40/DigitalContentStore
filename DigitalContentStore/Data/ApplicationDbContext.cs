using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DigitalContentStore.Models;

namespace DigitalContentStore.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Learner> Learners { get; set; }
        public DbSet<ContentCreator> ContentCreators { get; set; }
        public DbSet<Content> Contents { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<DeletedRecord> DeletedRecords { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<Purchase> Purchases { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Content>()
                .HasOne(c => c.ContentCreator)
                .WithMany(cc => cc.Contents)
                .HasForeignKey(c => c.ContentCreatorId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Purchase>()
                .HasOne(p => p.Learner)
                .WithMany()
                .HasForeignKey(p => p.LearnerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Purchase>()
                .HasOne(p => p.Content)
                .WithMany()
                .HasForeignKey(p => p.ContentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
