namespace Week8;

public abstract class Resource
{
    public string Name { get; private set; }
    public bool IsOpen { get; private set; }

    public abstract void Open();
    public abstract void Close();

}