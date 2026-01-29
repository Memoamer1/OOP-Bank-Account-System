using System;
using System.Security.Cryptography.X509Certificates;
namespace learing
{
    internal class Program
    {
        static void Main()
        {
           
            Employee employee = new Employee();
            employee.setFristName("jony");
            employee.setDate("10/6/2005");
            employee.setLastName("ahmed");
            employee.display();
            Console.WriteLine("___________________");
            customer c1 = new customer();
            c1.setLastCustomerDate("20/1/2026");
            c1.setLastName("Amer");
            c1.fristName = "mohamed";
            c1.phoneNumber = "+201021294394";
            c1.address = "Ciro";
            c1.display();



        }
    }
    
    
}
