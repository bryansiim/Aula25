namespace Aula25
{
    public class BankTerminal
    {
        //intancia da bank operations
        BankOperations bank = new BankOperations();

        public void Start()
        {
            var inExecution = true;

            while (inExecution)
            {
                DisplayMenu();
                string option = Console.ReadLine();

                if (option == "1")
                {
                    bank.CheckBalance();
                }
                else if (option == "2")
                {
                    bank.Deposit();
                }
                else if (option == "3")
                {
                    bank.Withdraw();
                }
                else if (option == "4")
                {
                    Console.WriteLine("Obrigado por usar nosso banco.");
                    break;
                }
                else
                {
                    Console.WriteLine("Opção inválida, tente novamente.");
                }
            }

        }
        
        public void DisplayMenu()
        {
            Console.WriteLine("=====Bank=====");
            Console.WriteLine("1- Checar saldo");
            Console.WriteLine("2- Depositar");
            Console.WriteLine("3- Sacar");
            Console.WriteLine("4- Sair");
        }
    }
}
