using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp._2CSharpLanguagesBasics.Convertingbetweenfloatingpointandintegraltypes.convertingBetweenFloatingPointAndIntegralTypes;

class convertingBetweenFloatingPointAndIntegralTypes
{
  static void Main(string[] args)
  {
    // All integral types can be implicitly converted to all floating-point types.
    int i = 1;
    float f = i;

    // The reverse conversion mus be explicit
    float f1 = 1.1F;
    int i1 = (int)f1;

    Console.WriteLine(i.GetType()); // System.Int32
    Console.WriteLine(f.GetType()); // System.Single

    Console.WriteLine(f1.GetType()); // System.Single
    Console.WriteLine(i1.GetType()); // SystemInt32

    /*
      Implicitly converting a large integral type to a floating-point type preserves
      magnitude but can occasionally lose precision. This is because floating-point types always 
      have more magnitude that integral types but can have less precision.
    */

    int i2 = 100000001;
    float f2 = i1; // Magnitude preserved, precision lost
    int i3 = (int)f2;

    Console.WriteLine(i2); // 100000001
    Console.WriteLine(f2); // 1
    Console.WriteLine(i3); // 1
  }
}