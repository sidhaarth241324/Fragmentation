using System;
using FileFragmentation.Controllers;

namespace FileFragmentation
{
	class Program
	{
		static void Main(string[] args)
		{
			AppController controller = new AppController();
			controller.Start();

			Console.WriteLine("Press any key to exit...");
			Console.ReadKey();
		}
	}
}
