using System.ComponentModel;

namespace assignment_c_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ////Q1 Q1: What will this print and explain what happens?
            //double d = 9.99;
            //int x = (int)d;
            //Console.WriteLine(x);
            9

            //    Q2: This code doesn’t compile. Fix it with the smallest change?
            //int n = 5;
            //double d2 = n / 2;
            //Console.WriteLine(d2);
            2
               // q3 Write the correct line to get age as int from user input
               int age = int.Parse(Console.ReadLine()!);

            //Q4
            string s = "12a";
            int x = int.Parse(s);
            Console.WriteLine(x);
❌
            //Q5 Print "Invalid" if conversion fails
            string s = "12a";

            if (int.TryParse(s, out int x))
            {
                Console.WriteLine(x);
            }
            else
            {
                Console.WriteLine("Invalid");
            }
            //Q6 object o = 10;
            //int a = (int)o;
            //Console.WriteLine(a + 1);
            11
            //    //Q7 
            // object o = 10;
            //long x = (long)o;
            //Console.WriteLine(x);
            InvalidCastException









        }



    }
}
