using System;
using System.IO;
using System.Windows.Forms;

namespace RemoteDesktopApp
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();
            
            if (args.Length > 0 && args[0].ToLower() == "server")
            {
                Application.Run(new ServerForm());
            }
            else if (args.Length > 0 && args[0].ToLower() == "client")
            {
                Application.Run(new ClientForm());
            }
            else
            {
                Application.Run(new ModeSelectionForm());
            }
        }
    }

     public enum AppMode
    {
        Server,
        Client
    }
}