using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net.Mail;
using System.Configuration;

namespace webassign1
{
    public partial class Contact : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            try
            {
              
                string fromEmail = ConfigurationManager.AppSettings["ContactFormFromEmail"];
                string appPassword = ConfigurationManager.AppSettings["ContactFormAppPassword"];
                string toEmail = ConfigurationManager.AppSettings["ContactFormToEmail"];

               
                string senderName = txtName.Text;
                string senderEmail = txtEmail.Text;
                string subject = txtSubject.Text;
                string messageBody = txtMessage.Text;

                
                MailMessage msg = new MailMessage();
                msg.From = new MailAddress(fromEmail, "WuGee Contact Form");
                msg.To.Add(new MailAddress(toEmail));
                msg.Subject = "New Contact Form Message: " + subject;

                // Construct a nice-looking email body
                msg.Body = $"You have a new message from the WuGee Math contact form:\n\n" +
                           $"From: {senderName}\n" +
                           $"Email: {senderEmail}\n\n" +
                           $"Message:\n{messageBody}";

                // Configure the SMTP client (for Gmail)
                SmtpClient client = new SmtpClient();
                client.Host = "smtp.gmail.com";
                client.Port = 587;
                client.EnableSsl = true;
                client.UseDefaultCredentials = false;
                client.Credentials = new System.Net.NetworkCredential(fromEmail, appPassword);

              
                client.Send(msg);

               
                litMessage.Text = "<div class='alert alert-success mt-3' role='alert'>✅ Thank you, your message has been sent successfully! We’ll get back to you soon.</div>";

                txtName.Text = "";
                txtEmail.Text = "";
                txtSubject.Text = "";
                txtMessage.Text = "";
            }
            catch (Exception ex)
            {
                litMessage.Text = "<div class='alert alert-danger mt-3' role='alert'>Error: Could not send message. Please try again later. " + ex.Message + "</div>";

                LogManager.LogEvent(null, null, "MAIL_SEND_FAIL", ex.Message, "Contact.aspx");
            }
        }
    }
    
}