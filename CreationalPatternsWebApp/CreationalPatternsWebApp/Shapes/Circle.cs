using System;
namespace CreationalPatternsWebApp
{
	public class Circle : IShape
	{
		private double _radius;

		public Circle(double radius)
		{
			_radius = radius;
		}
		public double Area()
		{
			return Math.PI * _radius * _radius;
		}
	}
}

