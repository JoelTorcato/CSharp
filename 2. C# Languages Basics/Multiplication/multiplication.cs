using System;  // Import the System namespace
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// System.IO contain types for input/output.

namespace CSharp._2CSharpLanguagesBasics.Multiplication.multiplication;

class multiplication
{
  static void Main(string[] args)
  {
    // Statements in C# execute sequentially and terminated by a semicolon.

    int x = 12 * 30; // (32-bit integer).
    Console.WriteLine(x); // 360 (No need to specify System)

    int FeetToInches(int feet)
    {
      // Statement block.

      int inches = feet * 12;
      return inches;
    }

    int EmptyParentheses()
    {
      int a = 1;
      int b = 2;
      int sum = a + b;

      return sum;
    }

    void SayHello()
    {
      Console.WriteLine("Hello, World");
    }

    Console.WriteLine(FeetToInches(30)); // 360
    Console.WriteLine(FeetToInches(1)); // 12

    Console.WriteLine(EmptyParentheses()); // 3

    SayHello();

    /*
      If a method doesn't receive input, use empty parentheses.
      If it doesn't return any-thing, use the void keyword.
    */
  }
}