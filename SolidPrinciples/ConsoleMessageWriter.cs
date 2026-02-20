namespace SolidPrinciples;

public class ConsoleMessageWriter : IMessageWriter
{
    public void writeMessage(string message)
    {
        Console.WriteLine(message);
    }
}