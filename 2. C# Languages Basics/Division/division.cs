using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp._2CSharpLanguagesBasics.Division.division;

class division
{
  static void Main(string[] args)
  {
    /*
      Division operations on integral types always eliminate the remainder (round toward zero).
      Dividing by a variable whose value is zero generates a runtime error.    
    */
    int a = 2 / 3;
    Console.WriteLine(a); // 0

    int b = 0;
    int c = 5 / b;
    Console.WriteLine(c); // throws DivideByZeroException
  }

  // Dividing by the literal or constant 0 generates a compile-time error.
}