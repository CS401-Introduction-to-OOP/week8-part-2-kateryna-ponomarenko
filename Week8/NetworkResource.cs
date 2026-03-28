namespace Week8;

public class NetworkResource: Resource, IDisposable
{
    public NetworkResource(string name, bool isOpen) : base(name, isOpen)
    {
    }
    public override void Close()
    {
        IsOpen = false;
    }

    public override void Open()
    {
        IsOpen = true;
    }

    public void Dispose()
    {
        Close();
    }
    
    
}