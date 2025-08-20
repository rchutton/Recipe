namespace Recipe.API.Services
{
    public class LocalMailService
    {
        private string _mailTo = "admin@mycompany.com";
        private string _mailFrom = "noreply@mycompany.com";

        public void Send(string subject, string message)
        {
            // In a real application, you would send an email here.
            // For this example, we will just simulate sending an email by writing to the console.
            Console.WriteLine($"Mail from: {_mailFrom} to: {_mailTo}, with {nameof(LocalMailService)}");
            Console.WriteLine($"Subject: {subject}");
            Console.WriteLine($"Message: {message}");
        }
    }
}
