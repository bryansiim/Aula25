using System.Security.Cryptography.X509Certificates;

namespace Aula25
{
    public class BankOperations
    {
        decimal balance = 1000;

        public void CheckBalance()
        {
            Console.WriteLine($"\nSeu saldo é de: R${balance}");
        }

        public void Deposit()
        {
            Console.WriteLine("Informe o valor a ser depositado: R$ ");

            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
            {
                balance += amount;
            }
            else
            {
                Console.WriteLine("Erro!! Valor inválido.");
            }
        }

        public void Withdraw()
        {
            Console.WriteLine("Informe o valor a ser retirado: R$");

            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
            {
                if (amount <= balance)
                {
                    balance -= amount;
                    Console.WriteLine($"Saque de R${amount} realizado com sucesso.");
                }
                else
                {
                    Console.WriteLine("Saldo insuficiente para realizar o saque.");
                }
            }
            else
            {
                Console.WriteLine("Erro!! Valor inválido.");
            }
        }
             
    }
}
