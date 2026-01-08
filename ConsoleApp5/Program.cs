using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    class Program
    {
        public class clinic
        {
            private string name;
            private int age;
            private int phone;

            public void setName(string n)
            {
                name = n;
            }

            public string getName()
            {
                return name;
            }

            public void setAge(int a)
            {
                age = a;
            }

            public int getAge()
            {
                return age;
            }

            public void setPhone(int p)
            {
                phone = p;
            }

            public int getPhone()
            {
                return phone;
            }

            public void choose(string illness)
            {
                Console.WriteLine("Your illness is : " + illness);
            }

            public void time(int time)
            {
                Console.WriteLine("You will arrive at " + time);
            }

            public void nextvisit(string next)
            {
                Console.WriteLine("You will visit us in " + next);
            }

            public void makeapt()
            {
                Console.WriteLine("hello " + getName() + " Your age is " + getAge() + " Your number is " + getPhone());
                Console.WriteLine("You have made the appointment succefully.");
            }
        }
        static void Main(string[] args)
        {
            clinic c = new clinic();
            c.setName("Ali");
            c.setAge(19);
            c.setPhone(01013451622);
            c.choose("flu");
            c.time(5);
            c.nextvisit("sunday");
            c.makeapt();
        }
    }
}
