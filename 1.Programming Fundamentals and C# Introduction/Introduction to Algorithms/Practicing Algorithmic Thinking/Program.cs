using System;

namespace CSharp.Program;

class Program
{
  static void Main(string[] args)
  {
    /*
      Algorithm

      1. Ask for the user's name
      2. Read the name
      3. Ask for the user's age
      4. Read the age
      5. Display a message using both name and age
    */
    /*
      Pseudocode

      START
        DISPLAY "What is your name?"
        READ name
        DISPLAY "How old are you?"
        READ age
        DISPLAY "Hello, " + name + ". You are " + age + "years old."
      END
    */

    Console.Write("What is your name? ");
    string name = Console.ReadLine();

    Console.Write("How old are you? ");
    string age = Console.ReadLine();

    Console.WriteLine("Hello, " + name + ". You are " + age + " years old.");
  }
}