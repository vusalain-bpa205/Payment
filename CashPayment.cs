using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12
{
    internal class CashPayment : Payment
    {
        public override void Pay()
        {
            Console.WriteLine("Nagd odenis edildi");
        }

    }
}
