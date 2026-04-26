using Hitham.Options;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using MimeKit;


namespace Hitham.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly SmtpOptions smtpoptions;
        private readonly ILogger<EmailSender> logger;

        public EmailSender(IOptions<SmtpOptions>  smtpoptions, ILogger<EmailSender> logger)
        {
            this.smtpoptions = smtpoptions.Value;
            this.logger = logger;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {

            try
            {
                var body = new TextPart(MimeKit.Text.TextFormat.Html);
                body.Text = htmlMessage;

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(smtpoptions.SenderName, smtpoptions.SenderEmail));
                message.Subject = subject;
                message.To.Add(new MailboxAddress(null, email));
                message.Body=body;

                var client = new SmtpClient();
                if (smtpoptions.UseSSL)
                {
                    client.SslProtocols = System.Security.Authentication.SslProtocols.Ssl3 |
                                         System.Security.Authentication.SslProtocols.Tls12 |
                                        System.Security.Authentication.SslProtocols.Tls11;
                    await client.ConnectAsync(smtpoptions.Host, smtpoptions.Port, SecureSocketOptions.Auto);
                }
                else
                     await client.ConnectAsync(smtpoptions.Host, smtpoptions.Port);

               await client.AuthenticateAsync(smtpoptions.SenderEmail,smtpoptions.Password);

                await client.SendAsync(message);
                await client.DisconnectAsync(true);

            }catch(Exception err)
            {
                logger.LogError(err, "Error while sending email  to {ReceiverId}", email);
            }

        }
    }
}
