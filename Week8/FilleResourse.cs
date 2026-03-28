namespace Week8;

public class FilleResourse : Resource, IDisposable
{
    public FilleResourse(string name, bool isOpen) : base(name, isOpen)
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