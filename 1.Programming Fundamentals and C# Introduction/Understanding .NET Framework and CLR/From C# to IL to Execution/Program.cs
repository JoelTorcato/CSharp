using System;

namespace CSharp.Program;

class Program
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
  }
}