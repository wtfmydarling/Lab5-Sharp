namespace Lab5_Sharp;

class Program
{
    static void Main(string[] args)
    {
        // top -> bottom: the lab class creates its own controller and database
        ILab lab = new Lab5();
        MenuTUI menu = new(lab.AllActions());
        
        menu.Run();
    }
}