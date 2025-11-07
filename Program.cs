using System;
using System.Collections.Generic;
using System.Linq;
using work.Core;

namespace work

{
    class Program
    {
        static void Main(string[] args)
        {
            VendingMachine vendingMachine = new VendingMachine();
            vendingMachine.Run();
        }
    }
}
