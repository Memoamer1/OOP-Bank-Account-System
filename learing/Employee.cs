using System;
using System.Collections.Generic;
using System.Text;

namespace learing
{
    internal class Employee: person
    {
        string date;
        int pay_grade;
        public Employee()
        {
            date = "20/6/2005";
            pay_grade = 0;
        }
        public Employee(string date, int pay_grade)
        {
            this.date = date;
            this.pay_grade = pay_grade;
        }
        public string getDate()
        {
            return date;
        }
        public void setDate(string date)
        {
            this.date = date;
        }
        public int getPay_grade()
        {
            return pay_grade;
        }
        public void setPay_grade(int pay_grade)
        {
            this.pay_grade = pay_grade;
        }
        public override void display()
        {
            base.display();
            Console.WriteLine("Date: " + date);
            Console.WriteLine("Pay Grade: " + pay_grade);

        }


    }
}
