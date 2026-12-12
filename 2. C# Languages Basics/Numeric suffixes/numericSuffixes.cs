using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp._2CSharpLanguagesBasics.Numericsuffixes.numericSuffixes;

class numericSuffixes
{
  static void Main(string[] args)
  {
    /*
      F - float - float f = 1.0F;
      D - double - double d = 1D;
      M - decimal - decimal d = 1.0M;
      U - uint - unit i = 1U;
      L - long - long i = 1L;
      UL - ulong - ulong i = 1UL;
    */

    /*
      The suffixes U and L are rarely necessary because the uint, long, and ulong types
      can nearly always be either inferred or implicitly converted from int.
    */
    long i = 5;
    Console.WriteLine(i); // 5
    Console.WriteLine(i.GetType()); // System.Int64

    /*
      The D suffix is technically redundant in that all literals with a decimal point are
      inferred to be double. And you can always add a decimal point to a numeric literal.
    */
    double x = 4.457;
    Console.WriteLine(x); // 4.457
    Console.WriteLine(x.GetType()); // System.Double

    /*
      The F and M suffixes are the most useful and should always be applied when
      specifying float or decimal literals. Without the F suffix, the following line would
      not compile, because 4.5 would be inferred to be of type double, which has no
      implicit conversion to float.
    */
    float f = 4.54F;
    Console.WriteLine(f); // 4,54
    Console.WriteLine(f.GetType()); // System.Single

    decimal d = -1.23M;
    Console.WriteLine(d); // 1,23
    Console.WriteLine(d.GetType()); // System.Decimal

    /*
      Precision:
      - Float represent data with single precision.
      - Double represent data with double precision.
      - Decimal has higher precision that Float and Double.

      Accuracy:
      - Float is less accurate than Double and Decimal.
      - Double is more accurate than Float but less accurate than Decimal.
      - Decimal is more accurate than Float and Double.
    */
  }
}