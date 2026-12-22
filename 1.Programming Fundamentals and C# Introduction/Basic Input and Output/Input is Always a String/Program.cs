using System;

namespace CSharp.Program;

class Program
{
  static void Main(string[] args)
  {
    Console.Write("Enter your age: ");
    string ageInput = Console.ReadLine();

    Console.WriteLine("You entered: " + ageInput);
  }
}