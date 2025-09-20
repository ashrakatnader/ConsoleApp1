using System.Runtime.Intrinsics.X86;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region 1
            Console.Write("number: ");
            int.TryParse(Console.ReadLine(), out int number);
            Console.WriteLine("number is " + number);
            #endregion

            #region 2
            string name = "ashrakat";
            bool isParsed = int.TryParse(name, out int x);
            Console.WriteLine("isparsed " + isParsed);
            Console.WriteLine("x is " + x);

            #endregion

            #region 3
            Double X = 5.2;
            Double Y = 2.2;
            Double result = X * Y;
            Console.WriteLine(result);
            #endregion

            #region 4
            string B = "ashrakat";
            string t = B.Substring(1, 4);
            Console.WriteLine(t);
            #endregion

            #region 5
            int A;
            A = 4;
            int b1 = A;
            A++;
            Console.WriteLine(A);
            Console.WriteLine(b1);
    #endregion

            #region 7
            string x1 = "ashraqat";
            string x2 = "nader";
            string fullname = x1 + " " + x2;
            Console.WriteLine("fullname : "+fullname);
            #endregion

            #region 8
            double principal = 1000;
            double rate = 5;
            double time = 2;
            double interest = (principal * rate * time) / 100;
            Console.WriteLine(interest);
            #endregion

            #region 9
            Console.Write("enter weight :");
            double weight = double.Parse(Console.ReadLine());
            Console.Write("enter height :");
            double height = double.Parse(Console.ReadLine());
            double bmi = weight / (height * height);
            Console.WriteLine("BMI = "+bmi);
            #endregion

            #region 10
            double.TryParse(Console.ReadLine(), out double degrees);
            if (degrees < 10) 
            {
                Console.WriteLine("Just Cold");
            }
            else if (degrees > 30) 
                {
                Console.WriteLine("Just hot");
            }
            else
            {
                Console.WriteLine("Just good");
            }


            #endregion

            #region 11
            Console. WriteLine("enter day");
            int.TryParse(Console.ReadLine(), out int day);
            Console.WriteLine("enter month");
            int.TryParse(Console.ReadLine(), out int month);
            Console.WriteLine("enter year");
            int.TryParse(Console.ReadLine(), out int year);
            if (day <= 30 && month <= 12) 
            {
                Console.WriteLine($"Today's daye : {day},{month},{year}");
                Console.WriteLine($"Today's daye : {day}/{month}/{year}");
                Console.WriteLine($"Today's daye : {day}-{month}-{year}");
            }
            else
            {
                Console.WriteLine("Please make sure day ≤ 30 and month ≤ 12.");
            }
            #endregion

            #region 12
            DateTime date = new DateTime(2024, 6, 14); Console.WriteLine($"The event is on {date:MM/dd/yyyy}");
            //The event is on 06/14/2024
            #endregion

            #region 13
            int d;
            d = Convert.ToInt32(!(30 < 20));
            //A value 1 will be assigned to d
            #endregion

            #region 14
            Console.WriteLine(13 / 2 + " " + 13 % 2);
            //6  1
            #endregion

            #region 15
            int num = 1, z = 5;


            if (!(num <= 0))
                Console.WriteLine(++num + z++ + " " + ++z);
            else
                Console.WriteLine(--num + z-- + " " + --z);
            //7 7 
            #endregion

        }

    }
}
