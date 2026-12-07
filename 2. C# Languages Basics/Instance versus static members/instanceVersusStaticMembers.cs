using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp._2CSharpLanguagesBasics.Instanceversusstaticmembers.instanceVersusStaticMembers;

class instanceVersusStaticMembers
{
  /*
    In the following code, the instance field Name pertains to an instance of a particular Panda,
    whereas Populations pertains to the set of all Panda instances. 
    We create two instances of the Panda, print their names, and then print the total population.
  */
  public class Panda
  {
    public string Name; // Instance field
    public static int Population; // Static field

    public Panda(string n) // Constructor
    {
      Name = n; // Assign the instance field
      Population = Population + 1; // Increment the static Population field
    }
  }
  static void Main(string[] args)
  {
    Panda p1 = new Panda("Pan Dee");
    Panda p2 = new Panda("Pan Dah");

    Console.WriteLine(p1.Name);
    Console.WriteLine(p2.Name);

    // Console.WriteLine(p1.Population); - Error
  }
}