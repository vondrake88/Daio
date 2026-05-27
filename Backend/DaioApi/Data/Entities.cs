using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DaioApi.Data;

public enum UserRole { Guest, Customer, Staff, Admin }
public enum QuoteStatus { Pending, InReview, Completed, Rejected }

[Table("users")]
public class UserEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Column("phone")]
    public string? Phone { get; set; }

    [Column("password_hash")]
    public string PasswordHash { get; set; } = string.Empty;

    [Column("role")]
    public UserRole Role { get; set; }

    [Column("is_banned")]
    public bool IsBanned { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    public ICollection<FavoriteEntity> Favorites { get; set; } = new List<FavoriteEntity>();
}

[Table("categories")]
public class CategoryEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("description")]
    public string? Description { get; set; }

    [Column("icon_name")]
    public string? IconName { get; set; }

    [Column("sort_order")]
    public int SortOrder { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    public ICollection<ProductEntity> Products { get; set; } = new List<ProductEntity>();
}

[Table("products")]
public class ProductEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("category_id")]
    public Guid CategoryId { get; set; }

    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("description")]
    public string? Description { get; set; }

    [Column("price")]
    public decimal Price { get; set; }

    [Column("unit")]
    public string Unit { get; set; } = string.Empty;

    [Column("image_url")]
    public string? ImageUrl { get; set; }

    [Column("is_available")]
    public bool IsAvailable { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    [ForeignKey(nameof(CategoryId))]
    public CategoryEntity? Category { get; set; }

    public ICollection<FavoriteEntity> Favorites { get; set; } = new List<FavoriteEntity>();
}

[Table("favorites")]
public class FavoriteEntity
{
    [Column("user_id")]
    public Guid UserId { get; set; }

    [Column("product_id")]
    public Guid ProductId { get; set; }

    [Column("added_at")]
    public DateTime AddedAt { get; set; }

    [ForeignKey(nameof(UserId))]
    public UserEntity? User { get; set; }

    [ForeignKey(nameof(ProductId))]
    public ProductEntity? Product { get; set; }
}

[Table("quote_requests")]
public class QuoteRequestEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("customer_id")]
    public Guid? CustomerId { get; set; }

    [Column("customer_name")]
    public string CustomerName { get; set; } = string.Empty;

    [Column("product_id")]
    public Guid? ProductId { get; set; }

    [Column("product_name")]
    public string ProductName { get; set; } = string.Empty;

    [Column("quantity")]
    public decimal Quantity { get; set; }

    [Column("unit")]
    public string Unit { get; set; } = string.Empty;

    [Column("notes")]
    public string? Notes { get; set; }

    [Column("status")]
    public QuoteStatus Status { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    [ForeignKey(nameof(CustomerId))]
    public UserEntity? Customer { get; set; }
}

[Table("messages")]
public class MessageEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("sender_id")]
    public Guid? SenderId { get; set; }

    [Column("sender_name")]
    public string SenderName { get; set; } = string.Empty;

    [Column("sender_email")]
    public string SenderEmail { get; set; } = string.Empty;

    [Column("subject")]
    public string Subject { get; set; } = string.Empty;

    [Column("body")]
    public string Body { get; set; } = string.Empty;

    [Column("is_read")]
    public bool IsRead { get; set; }

    [Column("sent_at")]
    public DateTime SentAt { get; set; }

    [ForeignKey(nameof(SenderId))]
    public UserEntity? Sender { get; set; }
}

[Table("gallery_photos")]
public class GalleryPhotoEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("title")]
    public string Title { get; set; } = string.Empty;

    [Column("image_url")]
    public string? ImageUrl { get; set; }

    [Column("category")]
    public string? Category { get; set; }

    [Column("uploaded_by")]
    public Guid? UploadedBy { get; set; }

    [Column("uploaded_at")]
    public DateTime UploadedAt { get; set; }
}

[Table("promotions")]
public class PromotionEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("title")]
    public string Title { get; set; } = string.Empty;

    [Column("description")]
    public string? Description { get; set; }

    [Column("image_url")]
    public string? ImageUrl { get; set; }

    [Column("discount_percent")]
    public decimal DiscountPercent { get; set; }

    [Column("valid_from")]
    public DateTime ValidFrom { get; set; }

    [Column("valid_to")]
    public DateTime ValidTo { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }
}

[Table("device_tokens")]
public class DeviceTokenEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("user_id")]
    public Guid UserId { get; set; }

    [Column("token")]
    public string Token { get; set; } = string.Empty;

    [Column("platform")]
    public string Platform { get; set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey(nameof(UserId))]
    public UserEntity? User { get; set; }
}
