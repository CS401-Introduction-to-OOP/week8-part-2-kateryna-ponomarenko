namespace Week8;
class Program
{
    public static void Main()
    {
        var file = new FileResourse("report.txt", false);
        var network = new NetworkResource("api.company.local", true);
        
        var manager = new ResourceManager<Resource>();
        
        manager.AddResource(file);
        manager.AddResource(network);
        
        Console.WriteLine($"file is open - {file.IsOpen}");
        manager.OpenAll();
        Console.WriteLine($"file is open - {file.IsOpen}");
        manager.CloseAll();
        Console.WriteLine($"file is open - {file.IsOpen}");
    }
    
}