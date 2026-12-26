using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace CinemaBookingSystem.Services;

public class EmailSender : IEmailSender
{
    private readonly IConfiguration _config;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<EmailSender> _logger;

    public EmailSender(IConfiguration config, IWebHostEnvironment env, ILogger<EmailSender> logger)
    {
        _config = config;
        _env = env;
        _logger = logger;
    }

    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        // Kept in User Secrets, never in the source code
        var from = _config["Email:Address"];
        var password = _config["Email:Password"];

        if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(password))
        {
            // No mail account yet: while developing, print the message in the console
            if (_env.IsDevelopment())
                _logger.LogWarning("Email to {Email} | {Subject} | {Message}", email, subject, htmlMessage);
            else
                _logger.LogError("Email settings are missing.");
            return;
        }

        using var client = new SmtpClient("smtp.gmail.com", 587)
        {
            EnableSsl = true,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(from, password)
        };
        using var message = new MailMessage(from, email, subject, htmlMessage) { IsBodyHtml = true };
        await client.SendMailAsync(message);
    }
}
