using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp._2CSharpLanguagesBasics.Overflow.overflow;

class overflow
{
  static void Main(string[] args)
  {
    int a = int.MinValue;
    a--;

    Console.WriteLine(a == int.MaxValue); // true
  }
}