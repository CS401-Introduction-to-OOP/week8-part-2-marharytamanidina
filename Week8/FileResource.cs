namespace Week8;

public class FileResource :  Resource, IDisposable
{
    private FileStream? _fs { get; set; } = null;
    
    public FileResource(string name, bool isOpen) : base(name, isOpen)
    { }
    
    public override void Open()
    {
        IsOpen = true;
    }

    public override void Close()
    {
        _fs.Dispose();
    }

    public void Dispose()
    {
        IsOpen = false;
    }
}