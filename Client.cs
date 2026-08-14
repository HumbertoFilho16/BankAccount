using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;

namespace BankAccount
{
    internal class Client
    {
        public int AccountNumber { get;}
        public string AccountName { get; set;}
        public double AccountBalance { get; private set; }

        public Client(int number, string name)
        {
            AccountNumber = number;
            AccountName = name;
        }
        public Client(int number, string name, double balance) : this(number, name)
        {
            AccountBalance = balance;
        }

        public void Deposit(double deposit) 
        {
            AccountBalance += deposit; 
        }

        public void Withdrawn(double withdrawn)
        {
            AccountBalance -= (withdrawn + 5.0);
        }

        public override string ToString()
        {
            return "Conta: " + AccountNumber + ", Titular: " + AccountName + ", Saldo: " + AccountBalance.ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}
