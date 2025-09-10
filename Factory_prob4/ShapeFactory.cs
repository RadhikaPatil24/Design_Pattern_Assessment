using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory_prob4
{
    public static class ShapeFactory
    {
        public static IShape GetShape(string shapeType)
        {
            switch (shapeType.ToLower())
            {
                case "circle":
                    return new Circle();
                case "square":
                    return new Square();
                default:
                    throw new ArgumentException("Invalid shape type");
            }
        }
    }

}
