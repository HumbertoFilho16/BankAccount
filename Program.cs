using System;
using System.Globalization;

namespace BankAccount
{
    class Program
    {
        static void Main(string[] args)
        {
;
            Client x;
            Console.Write("Numero da conta: ");
            int account = int.Parse(Console.ReadLine());

            Console.Write("Nome do titular: ");
            string name = Console.ReadLine();

            Console.Write("Vai ter deposito inicial? (s/n) ");
            char choice = char.Parse(Console.ReadLine());

            if (choice == 's')
            {
                Console.Write("Digite o valor do deposito: ");
                double deposit = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                x = new Client(account, name, deposit);
            }
            else
            {
                x = new Client(account, name);
            }

            Console.WriteLine($"Dados da conta \n {x}");

            Console.Write("Quer fazer outro deposito? (s/n) ");
            choice = char.Parse(Console.ReadLine());

            if (choice == 's')
            {
                Console.Write("Digite o valor do deposito: ");
                double deposit = double.Parse(Console.ReadLine());
                x.Deposit(deposit);
            }

            Console.WriteLine($"Dados atualizados da conta \n {x}");

            Console.Write("Quer fazer ou saque? (s/n) ");
            choice = char.Parse(Console.ReadLine());

            if (choice == 's')
            {
                Console.Write("Quanto você quer sacar? ");
                double withdrawn = double.Parse(Console.ReadLine());
                x.Withdrawn(withdrawn);
            }

            Console.WriteLine($"Dados atualizados da conta \n {x}");
        }
    }

}