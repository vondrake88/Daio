namespace Daio.Services;

public record ApiLoginResponse(string Token, DateTime ExpiresAt, ApiUserDto User);
public record ApiUserDto(string Id, string Name, string Email, string Role);
public record ApiCategoryDto(string Id, string Name, string? Description, string? IconName, int SortOrder);
public record ApiProductDto(string Id, string CategoryId, string Name, string? Description, decimal Price, string Unit, string? ImageUrl, bool IsAvailable, bool IsFavorite, string? Subcategory);
public record ApiQuoteDto(string Id, string CustomerName, string ProductName, decimal Quantity, string Unit, string? Notes, string Status, DateTime CreatedAt);
public record ApiMessageDto(string Id, string SenderName, string SenderEmail, string Subject, string Body, bool IsRead, DateTime SentAt);
public record ApiGalleryPhotoDto(string Id, string Title, string? ImageUrl, string? Category, DateTime UploadedAt);
public record ApiPromotionDto(string Id, string Title, string? Description, string? ImageUrl, decimal DiscountPercent, DateTime ValidFrom, DateTime ValidTo, bool IsActive);
public record ApiAdminUserDto(string Id, string Name, string Email, string? Phone, string Role, bool IsBanned, DateTime CreatedAt);
