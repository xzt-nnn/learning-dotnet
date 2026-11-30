using System;
using System.Collections.Generic;
using System.Text;

namespace FirstDemo.Models
{
    public class Animal
    {
        public string Name { get; set; }

        // virtual：允许子类重写
        public virtual void Eat()
        {

            Console.WriteLine($"{Name} 在吃东西");
        }
    }
}
