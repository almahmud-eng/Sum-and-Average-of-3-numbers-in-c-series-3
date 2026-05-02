using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SumAndAverageOf3Numbers
{
    class Program
    {
        static void Main(string[] args)
        {
            //Task-1
            //Sum and avg of 3 numbers! you need to take 3 inputs from user number1=3, number2=4,number3=5;
            int num1;
            int num2;
            int num3;
            Console.WriteLine("Input Number 1 : " );
            num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Number 1 is = " +num1);

            Console.WriteLine("Input Number 2 : ");
            num2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Number 1 is = " + num2);

            Console.WriteLine("Input Number 1 : ");
            num3 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Number 1 is = " + num3);

            int sum = num1 + num2 + num3;
            Console.WriteLine("The Sum is = " + sum);

            int avg = sum / 3;
            Console.WriteLine("The Avg is  =  " + avg);

            Console.ReadLine();

        } 
    }
}
