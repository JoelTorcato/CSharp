using System;

namespace CSharp.Program;

class Program
{
  static void Main(string[] args)
  {
    Console.Write("What is your name? ");
    string name = Console.ReadLine(); // Waits for the user to type something and press Enter.

    Console.WriteLine("Hello, " + name + "!");

    // Console.ReadLine always returns a string-even if the user types a number.
  }
}