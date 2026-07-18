using Microsoft.EntityFrameworkCore;
using LinkBox.BusinessObjects.Entities;

namespace LinkBox.DataAccess;

public class LinkBoxDbContext : DbContext
{
    public LinkBoxDbContext(DbContextOptions<LinkBoxDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Link> Links { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<Tag> Tags { get; set; } = null!;
    public DbSet<LinkTag> LinkTags { get; set; } = null!;
    public DbSet<Like> Likes { get; set; } = null!;
    public DbSet<SharedBox> SharedBoxes { get; set; } = null!;
    public DbSet<SharedBoxMember> SharedBoxMembers { get; set; } = null!;
    public DbSet<SharedBoxLink> SharedBoxLinks { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
        });

        // Link
        modelBuilder.Entity<Link>(entity =>
        {
            entity.HasOne(l => l.User)
                .WithMany(u => u.Links)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(l => l.Category)
                .WithMany(c => c.Links)
                .HasForeignKey(l => l.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // LinkTag (composite key)
        modelBuilder.Entity<LinkTag>(entity =>
        {
            entity.HasKey(lt => new { lt.LinkId, lt.TagId });

            entity.HasOne(lt => lt.Link)
                .WithMany(l => l.LinkTags)
                .HasForeignKey(lt => lt.LinkId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(lt => lt.Tag)
                .WithMany(t => t.LinkTags)
                .HasForeignKey(lt => lt.TagId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Tag
        modelBuilder.Entity<Tag>(entity =>
        {
            entity.HasIndex(t => t.Name).IsUnique();
        });

        // Like (unique constraint: one like per user per link)
        modelBuilder.Entity<Like>(entity =>
        {
            entity.HasIndex(l => new { l.UserId, l.LinkId }).IsUnique();

            entity.HasOne(l => l.User)
                .WithMany(u => u.Likes)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(l => l.Link)
                .WithMany(l => l.Likes)
                .HasForeignKey(l => l.LinkId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // SharedBox
        modelBuilder.Entity<SharedBox>(entity =>
        {
            entity.HasOne(sb => sb.Owner)
                .WithMany(u => u.OwnedSharedBoxes)
                .HasForeignKey(sb => sb.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // SharedBoxMember
        modelBuilder.Entity<SharedBoxMember>(entity =>
        {
            entity.HasIndex(sbm => new { sbm.SharedBoxId, sbm.UserId }).IsUnique();

            entity.HasOne(sbm => sbm.SharedBox)
                .WithMany(sb => sb.Members)
                .HasForeignKey(sbm => sbm.SharedBoxId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(sbm => sbm.User)
                .WithMany(u => u.SharedBoxMemberships)
                .HasForeignKey(sbm => sbm.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // SharedBoxLink
        modelBuilder.Entity<SharedBoxLink>(entity =>
        {
            entity.HasIndex(sbl => new { sbl.SharedBoxId, sbl.LinkId }).IsUnique();

            entity.HasOne(sbl => sbl.SharedBox)
                .WithMany(sb => sb.SharedBoxLinks)
                .HasForeignKey(sbl => sbl.SharedBoxId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(sbl => sbl.Link)
                .WithMany(l => l.SharedBoxLinks)
                .HasForeignKey(sbl => sbl.LinkId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(sbl => sbl.AddedByUser)
                .WithMany()
                .HasForeignKey(sbl => sbl.AddedByUserId)
                .OnDelete(DeleteBehavior.NoAction);
        });
    }
}
