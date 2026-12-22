using System;

namespace CSharp.Program;

class Program
{
  static void Main(string[] args)
  {
    string message = "Hello, memory safety!";
    Console.WriteLine(message);

    /*
      What Happens When You Run a Program?

      Step 1: You write C# code
      Step 2: You compile it
      Step 3: The compiler generates IL code
      Step 4: The CLR loads the IL and compiles it to native code
      Step 5: The program runs and prints the message
    */
  }
}