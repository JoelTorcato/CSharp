using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp._2CSharpLanguagesBasics.TypesandConversions.typesAndConversions;

class typesAndConversions
{
  static void Main(string[] args)
  {
    /*
      C# can convert between instances of compatibles types. 
      A conversion always creates a new value from an existing one.
      Conversions can be either implicit or explicit:
      implicit conversions happen automatically, and explicit conversions require a cast.
      In the following example, we implicitly convert an int to a long type (which has twice the bit capacity of an int)
      and explicitly cast an int to a short type (which has half the bit capacity of an int).
    */

    int x = 1234;
    long y = x;
    short z = (short)x;

    Console.WriteLine(x.GetType()); // int is a 32-bit integer
    Console.WriteLine(y.GetType()); // Implicit conversion to 64-bit integer
    Console.WriteLine(z.GetType()); // Explicit conversion to 16-bit integer
  }
}