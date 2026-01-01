using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleIfExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            Syntax for simple if:
             If (condition)                         //here condition is True it will go to inside if condition.
             {  //open curly backet                 //here condition is False it will not go inside of if condition.
              Statements;(here we can write c#code)
             }//close curly bracket

            */


            Console.WriteLine("enter a vaalue");//writeline is used to print the value in command prompt
            int a = int.Parse(Console.ReadLine());
//Console.ReadLine()   is used to read the text from comnad prompt.by default it reads the data in string format.due to that we need to parse the data to required format.
            Console.WriteLine("enter b value");
            int b = int.Parse(Console.ReadLine());
            if (a > b)   //here condition is True it will go to inside if condition.//here condition is False it will not go inside of if condition.
            {//open curly backet
                Console.WriteLine(" a is grater");
            }//close curly bracket
            Console.ReadLine();

        }
    }
}
