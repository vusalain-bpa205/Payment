using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12
{
    internal class CreditCardPayment :Payment
    {
        public override void Pay()
        {
            Console.WriteLine("Kredit kartı ilə ödəniş edildi");
        }

        public override void Refund()
        {
            Console.WriteLine("Kredit kartına geri qaytarıldı");
        }
    }

}

