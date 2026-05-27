using Microsoft.EntityFrameworkCore;

namespace DaioApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<CategoryEntity> Categories => Set<CategoryEntity>();
    public DbSet<ProductEntity> Products => Set<ProductEntity>();
    public DbSet<FavoriteEntity> Favorites => Set<FavoriteEntity>();
    public DbSet<QuoteRequestEntity> QuoteRequests => Set<QuoteRequestEntity>();
    public DbSet<MessageEntity> Messages => Set<MessageEntity>();
    public DbSet<GalleryPhotoEntity> GalleryPhotos => Set<GalleryPhotoEntity>();
    public DbSet<PromotionEntity> Promotions => Set<PromotionEntity>();
    public DbSet<DeviceTokenEntity> DeviceTokens => Set<DeviceTokenEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasPostgresEnum<UserRole>("public", "user_role");
        modelBuilder.HasPostgresEnum<QuoteStatus>("public", "quote_status");

        modelBuilder.Entity<FavoriteEntity>()
            .HasKey(f => new { f.UserId, f.ProductId });
    }
}
