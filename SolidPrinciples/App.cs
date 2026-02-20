namespace SolidPrinciples;

public class App
{
    private IMessageReader _messageReader;
    private IMessageWriter _messageWriter;
    
    public App(IMessageReader messageReader, IMessageWriter messageWriter)
    {
        _messageReader = messageReader;
        _messageWriter = messageWriter;
    }

    public void Run()
    {
        _messageWriter.writeMessage(_messageReader.ReadsMessage());
    }
}