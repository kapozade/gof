using System;
namespace CreationalPatternsWebApp
{
	public static class ShapeFactory
	{
		public static IShape CreateShape(string shapeType, double value1, double? value2 = null)
		{
			switch(shapeType)
			{
				case "circle":
					return new Circle(value1);

				case "square":
                    return new Square(value1);

				case "triangle":
					if (value2 == null)
						throw new ArgumentException("Second parameter need for triangle...");
                    return new Triangle(value1, value2.Value);

				default:
					throw new ArgumentException("Undefined shape...");
			}
		}
	}
}

