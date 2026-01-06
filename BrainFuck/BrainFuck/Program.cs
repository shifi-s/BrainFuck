// See https://aka.ms/new-console-template for more information
using BrainFuck;
class Program
{
    static void Main(string[] args)
    {
        Manager manager = new(args);
        manager.TryManage();
    }
}

