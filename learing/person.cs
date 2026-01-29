using System;
using System.Collections.Generic;
using System.Text;

namespace learing
{
    internal class person
    {
       public string fristName;
       public string lastName;
       public string address;
       public string phoneNumber;

        public person()
        {
            fristName = "Mohamed";
            lastName = "Amer";
            address = "Tala";
            phoneNumber = "1234567890";
        }
        public person(string fristName, string lastName, string address, string phoneNumber)
        {
            this.fristName = fristName;
            this.lastName = lastName;
            this.address = address;
            this.phoneNumber = phoneNumber;
        }
        public void setFristName(string fristName)
        {
            this.fristName = fristName;
        }
        public string getFristName()
        {
            return fristName;
        }
        public void setLastName(string lastName)
        {
            this.lastName = lastName;
        }
        public string getLastName()
        {
            return lastName;
        }
        public void setAddress(string address)
        {
            this.address = address;
        }
        public string getAddress()
        {
            return address;
        }
        public void setPhoneNumber(string phoneNumber)
        {
            this.phoneNumber = phoneNumber;
        }
        public string getPhoneNumber()
        {
            return phoneNumber;
        }
        public virtual void display()
            {
            Console.WriteLine("Frist Name: " + fristName);
            Console.WriteLine("Last Name: " + lastName);
            Console.WriteLine("Address: " + address);
            Console.WriteLine("Phone Number: " + phoneNumber);
        }
    }
}
