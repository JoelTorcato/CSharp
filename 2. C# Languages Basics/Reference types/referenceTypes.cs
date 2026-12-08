using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp._2CSharpLanguagesBasics.Referencetypes.referenceTypes;

class referenceTypes
{
  public class Point
  {
    public int X;
    public int Y;
  }
  static void Main(string[] args)
  {
    /*
      Assigning a reference-type variable copies the reference, not the object instance.
      This allows multiple variables to refer to the same object - something not ordinarily possible with value types.
    */

    Point p1 = new Point();
    p1.X = 7;

    Point p2 = p1; // Copies p1 reference

    Console.WriteLine(p1.X); // 7 
    Console.WriteLine(p2.X); // 7

    p1.X = 9; // Change p1.X

    Console.WriteLine(p1.X); // 9
    Console.WriteLine(p2.X); // 9

    Console.WriteLine(p1.Y); // 0
    Console.WriteLine(p2.Y); // 0

    p2.Y = 1;

    Console.WriteLine(p1.Y); // 1
    Console.WriteLine(p2.Y); // 1
  }
}