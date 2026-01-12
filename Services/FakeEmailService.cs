public class FakeEmailService : IEmailService
{
    public void Send(string message)
    {
        Console.WriteLine($"[FAKE] Email sent: {message}");
    }
}
