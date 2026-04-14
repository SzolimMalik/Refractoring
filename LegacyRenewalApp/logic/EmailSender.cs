using LegacyRenewalApp;

public class EmailSender : Sender
{
    string dest, subject, body;
    public EmailSender(string dest, string subject, string body)
    {
        this.dest = dest;
        this.subject = subject;
        this.body = body;
    }
    public void send()
    {
        if (!string.IsNullOrWhiteSpace(dest))
        {
            LegacyBillingGateway.SendEmail(dest, subject, body);
        }
    }
}