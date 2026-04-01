using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12
{
    internal class Payment
    {
        public decimal Amount { get; set; }

        public virtual void Pay()
        {
            Console.WriteLine("Ödəniş həyata keçirildi");
        }

        public virtual void Refund()
        {
            Console.WriteLine("Ödəniş geri qaytarıldı");
        }
    }

}

