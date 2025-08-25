using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExoTeacher_Student_POO
{
    class Person
    {
        protected int age;

        public void sayHello() 
        {
            Console.WriteLine("hello");
        }
        public void SetAge(int n) { this.age = n; }
    }
}
