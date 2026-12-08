using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp._2CSharpLanguagesBasics.Null.nullBuiltIn;

class nullBuiltIn
{
  public class Point
  {
    public int X;
    public int Y;
  }
  static void Main(string[] args)
  {
    Point p = null;
    Console.WriteLine(p == null);

    /*
      The following line generates a runtime error
      (a NullReferenceException si thrown):
      Console.WriteLine(p.X)
    */

    /*
      In contrast, a value type cannot ordinarily have a null value:
      
      struct Point {...}
      
      Point p = null; -> Compile-time error
      int x = null; -> Compile-time error
    */
  }
}