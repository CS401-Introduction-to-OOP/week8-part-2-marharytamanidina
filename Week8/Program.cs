using Week8;

var file = new FileResource("report.txt");
var network = new NetworkResource("api.company.local");
var manager = new ResourceManager<Resource>();
manager.Add(file);
manager.Add(network);
manager.OpenAll();

using(var res = new FileResource("file"))
{
    // Console.WriteLine(res.IsOpen);
    res.Open(); 
    // Console.WriteLine(res.IsOpen);
    res.Close();
    // Console.WriteLine(res.IsOpen);
}
manager.CloseAll();

Console.WriteLine("Done.");