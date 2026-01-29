using System;
using System.Collections.Generic;
using System.Text;

namespace learing
{
    internal class customer: person
    {
        public string lastCustomerDate;
        public customer()
        {
            lastCustomerDate = "0";
        }
        public customer(string lastCustomerDate)
        {
            this.lastCustomerDate = lastCustomerDate;
        }
        public string getLastCustomerDate()
        {
            return lastCustomerDate;
        }
        public void setLastCustomerDate(string lastCustomerDate)
        {
            this.lastCustomerDate = lastCustomerDate;
        }
        public override void display()
        {
            base.display();
            Console.WriteLine("Last Customer Date: " + lastCustomerDate);
        }
    }
}
