using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericMethod_2
{
    class Student
    {
        internal void StudentDisplay<T,K>(T sid, K sname)
        {
            Console.WriteLine("Student id is " + sid);
            Console.WriteLine("Student name is " + sname);
        }
        public void UpdateAge<T>(T age)
        {
            
            Console.WriteLine("updated age is " + age);
        }
        public void StudentMarks<T,K,R>(T sub1, K sub2, R sub3)
        {
          // dynamic total = sub1 + sub2 + sub3;
            Console.WriteLine("Subject 1 Marks is " + sub1);
            Console.WriteLine("Subject 2 Marks is " + sub2);
            Console.WriteLine("Subject 3 Marks is " + sub3);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Student obj = new Student();
            obj.StudentDisplay<int,string>(1, "ABC");
            obj.UpdateAge<int>(30);
            obj.StudentMarks<int,double,int>(80, 90, 99);
        }
    }
}
