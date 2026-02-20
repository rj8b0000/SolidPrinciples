namespace SolidPrinciples;

public class SocialMediaMessageWriter : IMessageWriter
{
    public void writeMessage(string message)
    {
        Console.WriteLine($"Social Media Message Post - {message}");
    }
}