using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATM
{
    internal class Customer
    {
        String Name;
        String LastName;
        String CardNumber;
        int Pin;
        double Balance;

        public Customer(string Name, String LastName, String CardNumber, int Pin, double Balance)
        {
            this .Name = Name;
            this .LastName = LastName;
            this .CardNumber = CardNumber;
            this .Pin = Pin;
            this .Balance = Balance;

        }
        // Geter
        public String GetName() 
        {
            return Name;
        }

        public int GetPin()
        {
            return Pin;
        }

        public String GetLastName()
        {
            return LastName;
        }

        public String GetCardNumber()
        {
            return CardNumber;
        }

        public double GetBalance()
        {
            return Balance;
        }

        // Seter

        public void SetName(String Name)
        {
            this .Name = Name;
        }

        public void SetLastName(String LastName)
        {
            this .LastName = LastName;
        }

        public void SetCardnumber(String CardNumber)
        {
            this .CardNumber = CardNumber;
        }

        public void SetPin(int Pin)
        {
            this .Pin = Pin;    
        }

        public void SetBalance(double Balance)
        {
            this .Balance = Balance;
        }
    }

    
}
