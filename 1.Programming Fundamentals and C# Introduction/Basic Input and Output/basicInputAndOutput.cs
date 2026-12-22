using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp.ProgrammingFundamentalsandCSharpIntroduction.BasicInputandOutput.basicInputAndOutput;

class basicInputAndOutput
{
  static void Main(string[] args)
  {
    // Displaying Output with Console.WriteLine
    Console.WriteLine("Welcome to the program!");

    Console.Write("Enter your name: ");
    Console.Write("Still waiting...\n");

    // Reading Input with Console.ReadLine
    Console.Write("What is your name? ");
    string name = Console.ReadLine(); // Waits for the user to type something and press Enter.

    Console.WriteLine("Hello, " + name + "!");

    // Console.ReadLine always returns a string-even if the user types a number.

    // Input is Always a String
    Console.Write("Enter your age: ");
    string ageInput = Console.ReadLine();

    Console.WriteLine("You entered: " + ageInput);
  }
}