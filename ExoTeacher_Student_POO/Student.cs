using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExoTeacher_Student_POO
{
    class Student : Person
    {
        public void GoToClasses()
        {
            Console.WriteLine("I'm going to class.");
        }

        public void displayAge() 
        {
            Console.WriteLine("My age is : {0} years ", this.age);
        }
    }

    
}
