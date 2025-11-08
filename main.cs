
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClientServerApp.Server;
using ClientServerApp.Client;

class Program
{
    [STAThread]
    public static async Task Main(string[] args)
    {
        Console.WriteLine("Person Management System");
        Console.WriteLine("1. Start Server");
        Console.WriteLine("2. Start Client");
        Console.Write("Choose mode (1 or 2): ");

        string choice = Console.ReadLine();

        if (choice == "1")
        {
            // Server mode
            var server = new Server();
            server.Start(5000);
            
            Console.WriteLine("Press any key to stop the server...");
            Console.ReadKey();
            server.Stop();
        }
        else if (choice == "2")
        {
            // Client mode
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
        else
        {
            Console.WriteLine("Invalid choice. Exiting...");
        }
    }
}
