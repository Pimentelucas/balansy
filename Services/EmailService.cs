using System.Net;
using System.Net.Mail;

namespace AluguelEquipamentosApi.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var smtpSettings = _configuration.GetSection("Smtp");
            var smtpClient = new SmtpClient(smtpSettings["Host"])
            {
                Port = int.Parse(smtpSettings["Port"]),
                Credentials = new NetworkCredential(smtpSettings["Username"], smtpSettings["Password"]),
                EnableSsl = bool.Parse(smtpSettings["EnableSsl"])
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(smtpSettings["From"]),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            mailMessage.To.Add(to);

            await smtpClient.SendMailAsync(mailMessage);
        }

        public async Task SendRentalRequestNotificationAsync(string ownerEmail, string renterName, string equipmentTitle)
        {
            var subject = "Nova solicitação de aluguel";
            var body = $"Olá, você recebeu uma nova solicitação de aluguel para o equipamento '{equipmentTitle}' de {renterName}.";
            await SendEmailAsync(ownerEmail, subject, body);
        }

        public async Task SendRentalConfirmationAsync(string renterEmail, string equipmentTitle)
        {
            var subject = "Aluguel confirmado";
            var body = $"Seu aluguel do equipamento '{equipmentTitle}' foi confirmado.";
            await SendEmailAsync(renterEmail, subject, body);
        }
    }
}
