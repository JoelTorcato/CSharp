using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp._2CSharpLanguagesBasics.Numericliteraltypeinference.numericLiteralTypeInference;

class numericLiteralTypeInference
{
  static void Main(string[] args)
  {
    Console.WriteLine(1.0.GetType()); // Double (double)
    Console.WriteLine(1E08.GetType()); // Double (double)
    Console.WriteLine(1.GetType()); // Int32 (int)
    Console.WriteLine(0xF0000000.GetType()); // UInt32 (uint)
    Console.WriteLine(0X100000000.GetType()); // Int64 (long)
  }
}