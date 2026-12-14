using System;
using System.Runtime.InteropServices;
using System.Windows;

namespace BoardGameDesktop
{
	internal class Program
	{
		[DllImport("kernel32.dll")]
		private static extern bool FreeConsole();

		[STAThread]
		static void Main(string[] args)
		{
			if (Array.IndexOf(args, "--stat") != -1)
			{
				Statisztika.indit();
			}
			else
			{
				FreeConsole();

				Application app = new Application();
				app.Run(new MainWindow());
			}
		}
	}
}