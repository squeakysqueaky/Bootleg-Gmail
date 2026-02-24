using System.Net;
using System.Net.Mail;
using System.Net.Mime;

try
{
    SmtpClient mySmtpClient = new SmtpClient("my.smtp.exampleserver.net");

    mySmtpClient.UseDefaultCredentials = false;
    System.Net.NetworkCredential basicAuthenticationInfo = new System.Net.NetworkCredential("username", "password");
    mySmtpClient.Credentials = basicAuthenticationInfo;

    MailAddress from = new MailAddress("test@example.com", "TestFromName");
    MailAddress to = new MailAddress("test2@example.com", "TestToName");
    MailMessage myMail = new System.Net.Mail.MailMessage(from, to);

    MailAddress replyTo = new MailAddress("reply@example.com");
    myMail.ReplyToList.Add(replyTo);
}