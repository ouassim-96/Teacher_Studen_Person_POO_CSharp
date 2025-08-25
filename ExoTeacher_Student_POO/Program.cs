using System;
using ExoTeacher_Student_POO;


Person p = new Person();
p.sayHello();

Student s = new Student();
s.GoToClasses();
s.SetAge(15);
s.sayHello();
s.displayAge();

Teacher t = new Teacher();
t.SetAge(55);
t.sayHello();
t.Explain();
