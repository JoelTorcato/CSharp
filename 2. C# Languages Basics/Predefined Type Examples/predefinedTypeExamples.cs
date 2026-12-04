using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp._2CSharpLanguagesBasics.PredefinedTypeExamples.predefinedTypeExamples;

class predefinedTypeExamples
{
  static void Main(string[] args)
  {
    string message = "Hello world";
    string upperMessage = message.ToUpper();

    Console.WriteLine(message); // Hello world
    Console.WriteLine(upperMessage); // HELLO WORLD

    int x = 2026;
    message = message + x.ToString();

    /*
      In this example, we called x.ToString() to obtain a string representation of the integer x.
      You can call .ToString() on a variable of almost any type.
    */

    Console.WriteLine(message); // Hello world2026

    bool simpleVar = false;

    if (simpleVar)
    {
      Console.WriteLine("This will not print");
    }

    int a = 5000;
    bool lessThatAMile = a < 5280;

    if (lessThatAMile)
    {
      Console.WriteLine("This will print");
    }
  }
}