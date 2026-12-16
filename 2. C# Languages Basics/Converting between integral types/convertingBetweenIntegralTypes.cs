using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp._2CSharpLanguagesBasics.Convertingbetweenintegraltypes.convertingBetweenIntegralTypes;

class convertingBetweenIntegralTypes
{
  static void Main(string[] args)
  {
    /*
      Integral type conversions are implicit when the destination type can represent every
      possible value of the source type. Otherwise, an explicit conversion is required.
    */

    int x = 12345; // int is a 32-bit integer
    long y = x; // Implicit conversion to 64-bit integral type
    short z = (short)x; // Explicit conversion to 16-bit integral type

    Console.WriteLine(x.GetType()); // System.Int32
    Console.WriteLine(y.GetType()); // System.Int64
    Console.WriteLine(z.GetType()); // System.Int16
  }
}