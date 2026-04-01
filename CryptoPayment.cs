using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12
{
    internal class CryptoPayment :Payment
    {
        public override void Pay()
        {
            Console.WriteLine("kripto ile odenis edildi");
        }
        public override void Refund()
        {
            Console.WriteLine("kripto geri qaytarildi");
        }
    }
}
