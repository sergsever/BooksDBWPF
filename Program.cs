using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BooksDbWPF
{
	public class Program
	{
		[STAThread]
		public static void Main(string[] args)
		{
			IHost host = Host.CreateDefaultBuilder()
			.ConfigureServices(services =>
			{
				services.AddSingleton<App>();
				services.AddSingleton<MainWindow>();
			})
			.Build();
			var app = host.Services.GetService<App>();
			app.Run();
		}
	}
}
