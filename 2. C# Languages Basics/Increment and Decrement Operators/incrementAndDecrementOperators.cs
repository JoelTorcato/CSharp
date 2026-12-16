using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp._2CSharpLanguagesBasics.IncrementandDecrementOperators.incrementAndDecrementOperators;

class incrementAndDecrementOperators
{
  static void Main(string[] args)
  {
    int x = 0, y = 0;

    Console.WriteLine(x++); // Outputs 0; x is now 1
    Console.WriteLine(++y); // Outputs 1; y is now 1

    Console.WriteLine(x); // 1
  }
}