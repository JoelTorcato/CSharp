using System;

namespace CSharp.Program;

class Program
{
  static void Main(string[] args)
  {
    Console.Write("Enter a single-digit number: ");
    string input = Console.ReadLine();

    if (input.Length > 0)
    {
      char digit = input[0];
      int asciiValue = (int)digit;
      string binary = Convert.ToString(asciiValue, 2);

      Console.WriteLine("Character: " + digit);
      Console.WriteLine("ASCII value: " + asciiValue);
      Console.WriteLine("Binary (of character): " + binary);
    }
  }
}