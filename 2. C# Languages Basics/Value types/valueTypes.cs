using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp._2CSharpLanguagesBasics.Valuetypes.valueTypes;

class valueTypes
{
  public struct Point
  {
    public int X;
    public int Y;
  }
  static void Main(string[] args)
  {
    Point p1 = new Point();
    p1.X = 7;

    Point p2 = p1; // Assignment causes copy
    p2.Y = 1;

    Console.WriteLine(p1.X); // 7
    Console.WriteLine(p2.X); // 7

    Console.WriteLine(p1.Y); // 0
    Console.WriteLine(p2.Y); // 1

    p1.X = 9; // Change p1.X

    Console.WriteLine(p1.X); // 9
    Console.WriteLine(p2.X); // 7
  }
}