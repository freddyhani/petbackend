using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using PetLife.Application.Interfaces.Services;

namespace PetLife.Infrastructure.Services;

public class SmtpEmailService : IEmailService
{
    private readonly IConfiguration _config;

    public SmtpEmailService(IConfiguration config) => _config = config;

    private async Task SendAsync(string toEmail, string subject, string body)
    {
        var smtp = new SmtpClient(_config["Smtp:Host"])
        {
            Port = int.Parse(_config["Smtp:Port"] ?? "587"),
            Credentials = new NetworkCredential(_config["Smtp:User"], _config["Smtp:Password"]),
            EnableSsl = true
        };

        var msg = new MailMessage
        {
            From = new MailAddress(_config["Smtp:From"] ?? _config["Smtp:User"]!, "PetLife Egypt"),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };
        msg.To.Add(toEmail);
        await smtp.SendMailAsync(msg);
    }

    public Task SendVerificationEmailAsync(string toEmail, string name, string token)
        => SendAsync(toEmail, "Verify your PetLife Egypt account",
            $"<p>Hi {name},</p><p>Click <a href='#'>here</a> to verify your email. Token: <b>{token}</b></p>");

    public Task SendOrderConfirmationAsync(string toEmail, string name, Guid orderId)
        => SendAsync(toEmail, "Order Confirmed – PetLife Egypt",
            $"<p>Hi {name},</p><p>Your order <b>{orderId}</b> has been confirmed. Thank you!</p>");

    public Task SendConsultationNotificationAsync(string toEmail, string name, string vetName)
        => SendAsync(toEmail, "Consultation Started – PetLife Egypt",
            $"<p>Hi {name},</p><p>Dr. <b>{vetName}</b> has started your consultation. Open the app to chat.</p>");
}
