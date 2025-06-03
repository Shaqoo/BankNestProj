using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using sib_api_v3_sdk.Api;
using sib_api_v3_sdk.Client;
using sib_api_v3_sdk.Model;
using Task = System.Threading.Tasks.Task;

namespace Application.Service.Send
{
    public class SendMessage(IConfiguration configuration)
    {
        public void SendMail(string subject, string message,string toEmail)
        {
            string apiKey = configuration["SendInBlue:Key"]!;
            sib_api_v3_sdk.Client.Configuration.Default.ApiKey["api-key"] = apiKey;
            var apiInstance = new TransactionalEmailsApi();
            string sender = "Bank Nest App";
            string senderEmail = "ShakirullahOhio@gmail.com";
            var mailSender = new SendSmtpEmailSender(sender, senderEmail);

            var emailRecipient = new SendSmtpEmailTo(toEmail);
            var listRecipients = new List<SendSmtpEmailTo>();
            listRecipients.Add(emailRecipient);
            Console.WriteLine(message);
            try
            {
                Console.WriteLine("Sending Message");
                var sendMail = new SendSmtpEmail(mailSender,listRecipients,null,null,null,message,subject);
                CreateSmtpEmail result = apiInstance.SendTransacEmail(sendMail);
                Console.WriteLine("Sent");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("Email Sent");
            }

        }
        public async Task SendEmailWithEmbeddedTextAsync(string toEmail, string subject, string messageText, List<SendSmtpEmailAttachment> attachments = null!)
        {
            string apiKey = configuration["SendInBlue:Key"]!;
            sib_api_v3_sdk.Client.Configuration.Default.ApiKey["api-key"] = apiKey;
            var apiInstance = new TransactionalEmailsApi();

            var sender = new SendSmtpEmailSender("Bank Nest App", "ShakirullahOhio@gmail.com");
            var recipient = new SendSmtpEmailTo(toEmail);
            var recipients = new List<SendSmtpEmailTo> { recipient };

            // Wrap your plain text inside your HTML email template
            string htmlContent = $@"
<!DOCTYPE html>
<html>
<head>
<meta charset='UTF-8' />
<meta name='viewport' content='width=device-width, initial-scale=1.0' />
<style>
  body {{
    font-family: 'Segoe UI', sans-serif;
    background-color: #f4f4f4;
    margin: 0; padding: 0;
  }}
  .container {{
    max-width: 600px;
    margin: 20px auto;
    background: white;
    padding: 20px;
    border-radius: 8px;
    box-shadow: 0 0 10px rgba(0,0,0,0.05);
  }}
  .footer {{
    font-size: 13px;
    color: #666;
    text-align: center;
    margin-top: 30px;
    border-top: 1px solid #ddd;
    padding-top: 15px;
  }}
</style>
</head>
<body>
  <div class='container'>
    <img src= 'https://localhost:7246/images/2436055c-5352-485c-8550-c2da23329f7a.jpg' alt='Bank Nest Logo' style='max-width:150px; display:block; margin: 0 auto 20px;' />
    <div>
      {System.Net.WebUtility.HtmlEncode(messageText).Replace("\n", "<br/>")}
    </div>
    <div class='footer'>
      <p>Contact Us: 08109094694</p>
      <p>Email: <a href='mailto:support@BankNest.com'>support@BankNest.com</a></p>
      <p>&copy; 2025 Bank Nest. All rights reserved.</p>
    </div>
  </div>
</body>
</html>";

            try
            {
                var email = new SendSmtpEmail(
                    sender: sender,
                    to: recipients,
                    subject: subject,
                    htmlContent: htmlContent,
                    attachment: attachments
                );

                await apiInstance.SendTransacEmailAsync(email);
                Console.WriteLine("Email sent successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Email sending failed: {ex.Message}");
            }
        }

        
    }
}
