using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp._2CSharpLanguagesBasics.CustomTypes.customTypes;

class customTypes
{
  public class UnitConverter
  {
    int ratio; // Field

    public UnitConverter(int unitRatio) // Constructor
    {
      ratio = unitRatio;
    }

    public int Convert(int unit) // Method
    {
      return unit * ratio;
    }

    /*
      A type contains data members and function members.
      The data member of UnitConverter is the field called ratio.
      The function members of UnitConverter are the Convert method and the UnitConverter's constructor.
    */

    public int Minus(int value)
    {
      return ratio - value;
    }
  }
  static void Main(string[] args)
  {
    UnitConverter feetToInchesConverter = new UnitConverter(12);
    UnitConverter milesToFeetConverter = new UnitConverter(5280);

    Console.WriteLine(feetToInchesConverter.Convert(30)); // 360
    Console.WriteLine(feetToInchesConverter.Convert(100)); // 1200

    Console.WriteLine(feetToInchesConverter.Convert(milesToFeetConverter.Convert(1))); // 63360

    Console.WriteLine(feetToInchesConverter.Minus(5)); // 7
  }
}