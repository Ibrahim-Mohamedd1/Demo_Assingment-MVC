using System.Net;
using System.Net.Mail;

namespace Route.Demo.Pl.Utilities
{
    public static class EmailSettings
    {
        public static bool SendEmail(Email email)
        {

            try
            {
                var client = new SmtpClient("smtp.gmail.com", 587);
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential("ibrahim@gmail.com", "asyu udrr rtsa qbal");
                client.Send("ibrahim.com", email.To, email.Subject, email.Body);

                return true;
            }
            catch(Exception)
            {
                return false;
            }
            
        }
    }
}
