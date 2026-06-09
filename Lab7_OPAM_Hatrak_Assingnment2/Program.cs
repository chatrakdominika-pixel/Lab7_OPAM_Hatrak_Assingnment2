namespace Lab7_OPAM_Hatrak_Assingnment2
{
    
    class BankTerminal
    {
        public Action<int> OnMoneyWithdraw;

        public void Withdraw(int amount)
        {
            Console.WriteLine($"Знято {amount} грн");
            OnMoneyWithdraw?.Invoke(amount);
        }
    }

    class Program
    {
        static void Main()
        {
            BankTerminal terminal = new BankTerminal();

            terminal.OnMoneyWithdraw += amount =>
                Console.WriteLine($"Отримано повідомлення про зняття {amount} грн");

            Console.WriteLine("Звичайна робота терміналу:");
            terminal.Withdraw(1000);

            Console.WriteLine();

            Console.WriteLine("Злом №1 - видалення підписників:");
            terminal.OnMoneyWithdraw = null;
            terminal.Withdraw(500);

            Console.WriteLine();

            Console.WriteLine("Злом №2 - виклик делегата без операції:");
            terminal.OnMoneyWithdraw += amount =>
                Console.WriteLine($"Фальшиве повідомлення: {amount} грн");

            terminal.OnMoneyWithdraw?.Invoke(9999);

            Console.ReadKey();
        }
    }
}