using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp.ProgrammingFundamentalsandCSharpIntroduction.UnderstandingNETFrameworkandCLR.understandingNetFrameworkAndClr;

class understandingNetFrameworkAndClr
{
  static void Main(string[] args)
  {
    // C# source code
    Console.WriteLine("Hello, CLR!");

    /* 
      Compiled to IL (simplified)
      IL_0000: ldstr "Hello, CLR!"
      IL_0005: call void [System.Console]Console::WriteLine(string)
      IL_000A: ret  
    */

    /*
      In C#, the CLR handles memory management for you. When you create an object, the CLR allocates memory for it.
      When the object is no longer needed, the CLR automatically cleans it up using a process called garbage collection.
    */
    string message = "Hello, memory safety!";
    Console.WriteLine(message);

    /*
      What Happens When You Run a Program?

      Step 1: You write C# code
      Step 2: You compile it
      Step 3: The compiler generates IL code
      Step 4: The CLR loads the IL and compiles it to native code
      Step 5: The program runs and prints the message
    */
  }
}