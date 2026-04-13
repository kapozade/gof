using System;
namespace CreationalPatternsWebApp
{
	public class ShapeRequest
	{
		public string ShapeType { get; set; } = string.Empty;
		public double Value1 { get; set; }
		public double? Value2 { get; set; }
	}
}

