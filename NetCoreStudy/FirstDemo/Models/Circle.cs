using FirstDemo.Abstracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace FirstDemo.Models
{
    internal class Circle : Shape
    {
        public double Radius { get; set; }
        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
    }
}
