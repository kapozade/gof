using System;
namespace CreationalPatternsWebApp
{
	public class Triangle : IShape
	{
		private readonly double _base;
        private readonly double _height;

        public Triangle(double triangleBase, double height)
		{
			_base = triangleBase;
			_height = height;
		}

		public double Area()
		{
			return (_height * _base) / 2;
		}
	}
}

