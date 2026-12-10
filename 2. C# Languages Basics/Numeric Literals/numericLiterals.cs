using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp._2CSharpLanguagesBasics.NumericLiterals.numericLiterals;

class numericLiterals
{
  static void Main(string[] args)
  {
    /*
      Integral-type literals can use decimal or hexadecimal notation;
      hexadecimal is denoted with the 0x prefix.
    */
    int x = 127;
    long y = 0x7F;


    // You can insert an underscore anywhere within a numeric literal to make it more readable;
    int million = 1_000_000;

    // You can specify numbers in binary with the 0b prefix.
    var b = 0b1010_1011_1100_1101_1110_1111;

    // Real literals can use decimal and/or exponential notation.
    double d = 1.5;
    double millionDouble = 1E06;

    Console.WriteLine(x);
    Console.WriteLine(y);

    Console.WriteLine(million);

    Console.WriteLine(b);

    Console.WriteLine(d);
    Console.WriteLine(millionDouble);
  }
}