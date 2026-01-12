public class EmailService : IEmailService
{
    public void Send(string message)
    {
        Console.WriteLine($"Sending email: {message}");
    }
}
