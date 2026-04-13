using System;
namespace CreationalPatternsWebApp
{
	public class Square : IShape
	{
		private double _side;

		public Square(double side)
		{
			_side = side;
		}
		public double Area()
		{
			return _side * _side;
		}
	}
}

