using System; // This tells the compiler that we want to use the System namespace, which contains useful classes like Console.
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp.ProgrammingFundamentalsandCSharpIntroduction.YourFirstCSharpProgram.yourFirstCSharpProgram;

class yourFirstCProgram // This defines a class named Program. In C#, all code must live inside a class.
{
  static void Main(string[] args)
  /*
    This is the Main method. It's where the program starts running. 
    The string[] args past allows the program to accept command-line arguments.
    The Main method must be static because it's called by the runtime before any objects are created.
  */
  {
    Console.WriteLine("Welcome to C#!");

    // If you want to print without to a new line, you can use Console.Write instead.
    Console.Write("This stays: ");
    Console.Write("on the same line.\n");

    // You can use Console.WriteLine to print numbers, variables, and even combine text.
    Console.WriteLine("The answer is " + 42);

    Console.WriteLine(); // This simply moves the cursor to the next line without printing anything.

    // You can have multiple classes and namespaces in a project, but only one Main method is used as the starting point.

    /*
      Use meaning ful namespace and class names that reflect the purpose of your code.
      This makes your projects easier to navigate as they grow.
    */
  }
}