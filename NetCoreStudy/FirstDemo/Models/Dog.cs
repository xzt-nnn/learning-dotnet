using System;
using System.Collections.Generic;
using System.Text;

namespace FirstDemo.Models
{
    public class Dog : Animal
    {
        public override void Eat()
        {
            Console.WriteLine($"{Name} 在啃骨头");
        }
        public void Bark()
        {
            base.Eat(); // 先执行父类原来的Eat
            Console.WriteLine("汪汪汪");
        }
    }
}
