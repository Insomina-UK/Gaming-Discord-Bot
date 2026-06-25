using GamingDiscordBot;
using System;
using System.Windows.Forms;

namespace GamingDiscordBot
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}