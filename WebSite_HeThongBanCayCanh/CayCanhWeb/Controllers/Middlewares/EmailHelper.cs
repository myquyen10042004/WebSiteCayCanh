using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

public static class EmailHelper
{
    public static async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        var smtp = new SmtpClient("smtp.gmail.com")
        {
            Port = 587,
            Credentials = new NetworkCredential("happyrice1111@gmail.com", "fafd kbzf sggk ksdd"),
            EnableSsl = true
        };

        var msg = new MailMessage("happyrice1111@gmail.com", toEmail, subject, body);

        await smtp.SendMailAsync(msg);
    }
}
