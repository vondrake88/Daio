namespace DaioApi;

public record LoginRequest(string Email, string Password);

public record RegisterRequest(string Name, string Email, string Password, string? Phone);

public record AuthResponse(string Token, DateTime ExpiresAt, UserProfileDto User);

public record UserProfileDto(Guid Id, string Name, string Email, string Role);

public record CategoryDto(Guid Id, string Name, string? Description, string? IconName, int SortOrder);

public record ProductDto(
    Guid Id,
    Guid CategoryId,
    string Name,
    string? Description,
    decimal Price,
    string Unit,
    string? ImageUrl,
    bool IsAvailable,
    bool IsFavorite);

public record QuoteCreateRequest(
    Guid? ProductId,
    string ProductName,
    decimal Quantity,
    string Unit,
    string? Notes,
    string? GuestName,
    string? GuestEmail);

public record QuoteDto(
    Guid Id,
    string CustomerName,
    string ProductName,
    decimal Quantity,
    string Unit,
    string? Notes,
    string Status,
    DateTime CreatedAt);

public record UpdateStatusRequest(string Status);

public record MessageCreateRequest(
    string SenderName,
    string SenderEmail,
    string Subject,
    string Body);

public record MessageDto(
    Guid Id,
    string SenderName,
    string SenderEmail,
    string Subject,
    string Body,
    bool IsRead,
    DateTime SentAt);

public record GalleryPhotoDto(
    Guid Id,
    string Title,
    string? ImageUrl,
    string? Category,
    DateTime UploadedAt);

public record GalleryCreateRequest(string Title, string? ImageUrl, string? Category);

public record PromotionDto(
    Guid Id,
    string Title,
    string? Description,
    string? ImageUrl,
    decimal DiscountPercent,
    DateTime ValidFrom,
    DateTime ValidTo,
    bool IsActive);

public record PromotionSaveRequest(
    string Title,
    string? Description,
    string? ImageUrl,
    decimal DiscountPercent,
    DateTime ValidFrom,
    DateTime ValidTo,
    bool IsActive);

public record UserDto(
    Guid Id,
    string Name,
    string Email,
    string? Phone,
    string Role,
    bool IsBanned,
    DateTime CreatedAt);
