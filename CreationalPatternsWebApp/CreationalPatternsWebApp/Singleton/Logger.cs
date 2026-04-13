using System;
//Systems; this line is for usages that under the system. 
namespace CreationalPatternsWebApp
{
	public sealed class Logger
		//sealed class: this kind of class, can not be legacy by the other classes.
	{
		private static readonly Lazy<Logger> _instance =
			new Lazy<Logger>(() => new Logger());
		// static means, you can reach this method from eveywhere.
		public static Logger Instance => _instance.Value;
		// we can reach with Logger.Instance from everywhere.
		public Logger()
		{
		}
		public void Log(string message)
		{
			Console.WriteLine($"[LOG] {message}");
		}
	}
}

