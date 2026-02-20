namespace SolidPrinciples;

public class ConsoleMessageReader : IMessageReader
{
    public string ReadsMessage()
    {
        return "Hello World!";
    }
}