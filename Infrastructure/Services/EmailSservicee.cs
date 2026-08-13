using Application.DTOs.Contact;
using Application.Interfaces;
using Domain.Common;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using MimeKit;
using System;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class EmailSservicee: IEmailSservicee
    {
        private readonly IConfiguration _configuration;

        public EmailSservicee(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task<ApiResponse<bool>> SendEmailAsync(string recipientEmail, string subject, string htmlMessage)
        {
            try
            {
                var emailSettings = _configuration.GetSection("EmailSettingss");
                var server = emailSettings["Server"];
                var port = int.Parse(emailSettings["Port"] ?? "587");
                var senderName = emailSettings["SenderName"];
                var senderEmail = emailSettings["SenderEmail"];
                var password = emailSettings["Password"];

                var email = new MimeMessage();
                email.From.Add(new MailboxAddress(senderName, senderEmail));
                email.To.Add(new MailboxAddress("Patient", recipientEmail));
                email.Subject = subject;

                var builder = new BodyBuilder
                {
                    HtmlBody = htmlMessage
                };

                email.Body = builder.ToMessageBody();

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(server, port, MailKit.Security.SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(senderEmail, password);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);

                return new ApiResponse<bool>(true, "Email sent successfully.", 200);
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, $"Failed to send email: {ex.Message}", 500, false);
            }
        }

        public async Task<ApiResponse<bool>> SendMessageToHospitalAsync(SendHospitalMessageDto dto)
        {
            try
            {
                var emailSettings = _configuration.GetSection("EmailSettingss");

                var server = emailSettings["Server"];
                var port = int.Parse(emailSettings["Port"] ?? "587");
                var senderName = emailSettings["SenderName"];
                var senderEmail = emailSettings["SenderEmail"];
                var hospitalReceiverEmail = emailSettings["HospitalReceiverEmail"];
                var password = emailSettings["Password"];

                var email = new MimeMessage();
                // 1. إيميل الخروج الرسمي (عشان جيميل يوافق يبعت)
                email.From.Add(new MailboxAddress(senderName, senderEmail));

                // 2. إيميل المريض الحقيقي عشان لو حبيت تعمل "رد" (Reply) يروح له مباشرة
                email.ReplyTo.Add(new MailboxAddress(dto.SenderName, dto.SenderEmail));

                // 3. إيميل إدارة المستشفى المستقبل
                email.To.Add(new MailboxAddress("Hospital Administration", hospitalReceiverEmail));

                // 4. عنوان الإيميل مدمج فيه اسم وموضوع رسالة المريض
                email.Subject = $"رسالة جديدة من تواصل الموقع: {dto.SenderName}";
                var builder = new BodyBuilder
                {
                    HtmlBody = $"<h3>New message from: {dto.SenderName} ({dto.SenderEmail})</h3>" +
                               $"<p>{dto.MessageBody}</p>"
                };

                email.Body = builder.ToMessageBody();

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(server, port, MailKit.Security.SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(senderEmail, password);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);

                return new ApiResponse<bool>(true, "Message sent to hospital successfully.", 200);
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, $"Failed to send email: {ex.Message}", 500, false);
            }
        }
    }
}