using System;

namespace BankAccount
{
    class Program
    {
        static void Main(string[] args)
        {
            int account;
            string name;
            double deposit = 0.0;
            char choice;

            Console.Write("Numero da conta: ");
            account = int.Parse(Console.ReadLine());

            Console.Write("Nome do titular: ");
            name = Console.ReadLine();

            Console.Write("Vai ter deposito inicial? (s/n) ");
            choice = char.Parse(Console.ReadLine());

            if (choice == 's')
            {
                Console.Write("Digite o valor do deposito: ");
                deposit = double.Parse(Console.ReadLine());
            }

            Client x = new Client(account, name, deposit);

            Console.WriteLine($"{x.AccountName}, {x.AccountNumber}, {x.AccountBalance.ToString("F2")}");

            Console.Write("Quer fazer outro deposito? (s/n) ");
            choice = char.Parse(Console.ReadLine());

            if (choice == 's')
            {
                Console.Write("Digite o valor do deposito: ");
                deposit = double.Parse(Console.ReadLine());
                x.Deposit(deposit);
            }

            Console.WriteLine($"{x.AccountName}, {x.AccountNumber}, {x.AccountBalance.ToString("F2")}");

            Console.Write("Quer fazer ou saque? (s/n) ");
            choice = char.Parse(Console.ReadLine());

            if (choice == 's')
            {
                Console.Write("Quanto você quer sacar? ");
                double withdrawn = double.Parse(Console.ReadLine());
                x.Withdrawn(withdrawn);
            }

            Console.WriteLine($"{x.AccountName}, {x.AccountNumber}, {x.AccountBalance.ToString("F2")}");
        }
    }

}