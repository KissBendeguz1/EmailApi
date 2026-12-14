using MailKit;
using MimeKit;
using MimeKit.Text;
using SendMailApi.Models.Dtos;

namespace SendMailApi.Services.Interfaces
{
    public class Send : ISend
    {
        private readonly IConfiguration _configuration;

        public Send(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void SendMail(SendMailDto sendMailDto)
        {
            var email = new MimeKit.MimeMessage();
            email.From.Add(MailboxAddress.Parse(_configuration.GetSection("EmailSettings:EmailUsername").Value!));
            email.To.Add(MailboxAddress.Parse(sendMailDto.To));
            email.Subject = sendMailDto.Subject;
            email.Body = new TextPart(TextFormat.Html) { Text = sendMailDto.Body };

            using var smtp = new MailKit.Net.Smtp.SmtpClient();
            smtp.Connect(_configuration.GetSection("EmailSettings:EmailHost").Value!, 587, MailKit.Security.SecureSocketOptions.StartTls);
            smtp.Authenticate(_configuration.GetSection("EmailSettings:EmailUsername").Value!, _configuration.GetSection("EmailSettings:EmailPassword").Value!);
            smtp.Send(email);
            smtp.Disconnect(true);
        }
    }
}
