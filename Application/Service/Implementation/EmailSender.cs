using System.Net;
using System.Net.Mail;
using Amazon.SimpleEmailV2;
using Amazon.SimpleEmailV2.Model;
using Application.Service.Interface;
using Application.ViewModels;
using Data.Service;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Application.Service.Implementation
{
    public class EmailSender : IEmailSender
    {
        public EmailSender(IOptions<AuthMessageSenderOptions> optionsAccessor, IWebHostEnvironment env)
        {
            _env = env;
            Options = optionsAccessor.Value;
        }
        private AuthMessageSenderOptions Options { get; } //set only via Secret Manager
        private IWebHostEnvironment _env { get; } //set only via Secret Manager

        public Task SendEmailAsync(string host, int? port, bool ssl, string emailSender, string password, string email, string subject, string message, string fromName, string fromEmail)
        {
            return Execute(host, port, ssl, emailSender, password, subject, message, email, fromName, fromEmail);
        }

        public Task<bool> SendEmailSESAsync(string email, string subject, string message, string fromEmail)
        {
            return ExecuteSES(subject, message, email, fromEmail);
        }


        // private Task Execute(string host, int? port, bool ssl, string emailSender, string password, string subject, string message, string emails, string fromName, string fromEmail)
        // {
        //     SmtpClient client = new SmtpClient(host)
        //     {
        //         UseDefaultCredentials = false,
        //         Credentials = new NetworkCredential(emailSender, password),
        //         Port = port!.Value,//587,
        //         EnableSsl = ssl
        //     };
        //
        //     MailMessage mailMessage = new MailMessage
        //     {
        //         From = new MailAddress(fromEmail, fromName),
        //         Subject = subject,
        //         Body = message,
        //         IsBodyHtml = true,
        //         SubjectEncoding = System.Text.Encoding.UTF8,
        //         BodyEncoding = System.Text.Encoding.UTF8,
        //     };
        //     if (!string.IsNullOrEmpty(emails))
        //     {
        //         foreach (var email in emails.Split(','))
        //         {
        //             mailMessage.To.Add(new MailAddress(email));
        //         }
        //     }
        //     return client.SendMailAsync(mailMessage);
        // }
        private async Task Execute(string host, int? port, bool ssl, string emailSender, string password, string subject, string message, string emails, string fromName, string fromEmail)
        {
            try
            {
               //  var email = new MimeMessage();
               //  email.Sender = MailboxAddress.Parse(emailSender);
               //  
               //  if (!string.IsNullOrEmpty(fromName))
               //      email.Sender.Name = fromName;
               //  
               //  email.From.Add(new MailboxAddress(fromName, fromEmail));
               //  if (!string.IsNullOrEmpty(emails))
               //  {
               //      foreach (var mail in emails.Split(","))
               //      {
               //          email.To.Add(MailboxAddress.Parse(mail));
               //      }
               //  }
               //  
               //  // email.From.Add(new MailAddress(fromEmail, fromName))
               // // email.To.Add(MailboxAddress.Parse(emails));
               //  email.Subject = subject;
               //  email.Body = new TextPart(TextFormat.Html) { Text = message };
               //
               //  // send email
               //  using (var smtp = new SmtpClient())
               //  {
               //      await smtp.ConnectAsync(host, (int)port, SecureSocketOptions.StartTls);
               //      await smtp.AuthenticateAsync(emailSender, password);
               //      await smtp.SendAsync(email);
               //      await smtp.DisconnectAsync(true);
               //  }

               SmtpClient client = new SmtpClient(host)
               {
                   UseDefaultCredentials = false,
                   Credentials = new NetworkCredential(emailSender, password),
                   Port = port!.Value,//587,
                   EnableSsl = ssl
               };
               
               MailMessage mailMessage = new MailMessage
               {
                   From = new MailAddress(fromEmail, fromName),
                   Subject = subject,
                   Body = message,
                   IsBodyHtml = true,
                   SubjectEncoding = System.Text.Encoding.UTF8,
                   BodyEncoding = System.Text.Encoding.UTF8,
               };
               if (!string.IsNullOrEmpty(emails))
               {
                   foreach (var email in emails.Split(','))
                   {
                       mailMessage.To.Add(new MailAddress(email));
                   }
               }
               await client.SendMailAsync(mailMessage);
            }
            catch
                (Exception ex)
            {
    
            }
        }



        private async Task<bool> ExecuteSES(string subject, string message, string emails, string fromEmail)
        {

            try
            {
                AmazonSimpleEmailServiceV2Client client = new AmazonSimpleEmailServiceV2Client(Config.RegionEndpoint);

                if (_env.IsDevelopment())
                {
                    client = new AmazonSimpleEmailServiceV2Client(Config.AWSAccessKey, Config.AWSSecretKey, Config.RegionEndpoint);
                }

                //client.pro
                var request = new SendEmailRequest
                {
                    FromEmailAddress = fromEmail,
                    Destination = new Destination
                    {
                        ToAddresses = emails.Split(",").ToList()
                    },
                    Content = new EmailContent
                    {
                        Simple = new Message()
                        {
                            Subject = new Content()
                            {
                                Charset = "UTF-8",
                                Data = subject
                            },
                            Body = new Body()
                            {
                                Html = new Content()
                                {
                                    Charset = "UTF-8",
                                    Data = message
                                },
                                Text = new Content()
                                {
                                    Charset = "UTF-8",
                                    Data = message
                                }
                            }
                        }
                    }
                };
                var result = await client.SendEmailAsync(request);
                if (result.HttpStatusCode == HttpStatusCode.OK)
                {
                    return true;
                }
            }
            catch (Exception e)
            {
               
            }
            return false;
        }


    }

}
