using System;
using System.Collections.Generic;
using System.Text;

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
            AccountBalance = 0.0;
        }
        public Client(int number, string name, double balance)
        {
            AccountNumber = number;
            AccountName = name;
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

    }
}
