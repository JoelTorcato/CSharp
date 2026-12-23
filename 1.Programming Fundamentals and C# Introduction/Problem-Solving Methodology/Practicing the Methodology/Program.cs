using System;

namespace CSharp.Program;

class Program
{
  static void Main(string[] args)
  {
    Console.Write("What is your favorite food? ");
    string food = Console.ReadLine();

    Console.WriteLine("Yum! I like " + food + " too.");
  }
}