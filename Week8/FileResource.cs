namespace Week8;

public class FileResource :  Resource, IDisposable
{
    public FileResource(string name) : base(name)
    { }
    
    public override void Open()
    {
        IsOpen = true;
    }

    public override void Close()
    {
        Dispose();
    }

    public void Dispose()
    {
        IsOpen = false;
    }
}