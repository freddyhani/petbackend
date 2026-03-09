namespace PetLife.Application.Interfaces.Services;

public interface IEmailService
{
    Task SendVerificationEmailAsync(string toEmail, string name, string token);
    Task SendOrderConfirmationAsync(string toEmail, string name, Guid orderId);
    Task SendConsultationNotificationAsync(string toEmail, string name, string vetName);
}

public interface IImageService
{
    Task<string> UploadImageAsync(Stream imageStream, string folderName, string fileName);
    Task DeleteImageAsync(string imageUrl);
}

public interface IJwtService
{
    string GenerateAccessToken(Guid userId, string email, string role);
    string GenerateRefreshToken();
    (Guid userId, string email, string role)? ValidateAccessToken(string token);
}
