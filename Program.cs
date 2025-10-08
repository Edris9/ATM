namespace ATM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            void PrintOptions()
            {
                Console.WriteLine("please choose one of the following options ... ");
                Console.WriteLine("1. Deposit.");
                Console.WriteLine("2. Withdraw.");
                Console.WriteLine("3. Show Balance.");
                Console.WriteLine("4. Exit.");
            }

            void Deposit(Customer CurrentUser)
            {
                Console.WriteLine("How much mony would you like to deposit?");
                double deposit = Double.Parse(Console.ReadLine());
                CurrentUser.SetBalance(CurrentUser.GetBalance() + deposit);
                Console.WriteLine("Thanks, your new balance is " + CurrentUser.GetBalance());
            }

            void Withdraw(Customer CurrentUser)
            {
                Console.WriteLine("How much mony would you like to withdraw?");
                double withdraw = Double.Parse(Console.ReadLine());
                if (CurrentUser.GetBalance() < withdraw)
                {
                    Console.WriteLine("Insufficient balance :(");
                }
                else
                {
                    CurrentUser.SetBalance(CurrentUser.GetBalance() - withdraw);
                    Console.WriteLine("Your new balance is " + CurrentUser.GetBalance());
                }
            }

            void ShowBalance(Customer CurrentUser)
            {
                Console.WriteLine("Your balace is " + CurrentUser.GetBalance());
            }

            List<Customer> customers = new List<Customer>();
            customers.Add(new Customer("0739387521", 123, "Edris", "Kohestani", 1130.000));
            customers.Add(new Customer("0739387522", 122, "Hasib", "Kohestani", 1170.000));
            customers.Add(new Customer("0739387523", 133, "Arezoo", "Kohestani", 115.000));
            customers.Add(new Customer("0739387524", 112, "Azita", "Kohestani", 1140.000));
            customers.Add(new Customer("0739387525", 133, "Daniel", "Kohestani", 1410.000));
            customers.Add(new Customer("0739387526", 112, "Mamma", "Kohestani", 1310.000));
            customers.Add(new Customer("0739387527", 111, "Pappa", "Kohestani", 1230000));

            Console.WriteLine("Welcome to simple ATM  ");
            Console.WriteLine("Please inster your debit card....");
            String DebitCard = "";
            Customer CurrentUser;

            while (true)
            {
                try
                {
                    DebitCard = Console.ReadLine();
                    CurrentUser = customers.FirstOrDefault(a => a.GetCardNumber() == DebitCard);
                    if (CurrentUser != null) { break; }
                    else
                    {
                        Console.WriteLine("Card not recognized. Please try agin");
                    }
                }
                catch
                {
                    Console.WriteLine("Card not recognized. Please try agin");
                }
            }

            Console.WriteLine("Please enter your pin: ");
            int UserPin = 0;
            while (true)
            {
                try
                {
                    UserPin = int.Parse(Console.ReadLine());
                    if (CurrentUser.GetPin() == UserPin) { break; }
                    else
                    {
                        Console.WriteLine("Inncorent pin, please try agin");
                    }
                }
                catch
                {
                    Console.WriteLine("Inncorent pin, please try agin");
                }
            }

            Console.WriteLine("welcome " + CurrentUser.GetName() + " " + CurrentUser.GetLastName() + " :)");
            int option = 0;
            do
            {
                PrintOptions();
                try
                {
                    option = int.Parse(Console.ReadLine());
                }
                catch { }
                if (option == 1) { Deposit(CurrentUser); }
                else if (option == 2) { Withdraw(CurrentUser); }
                else if (option == 3) { ShowBalance(CurrentUser); }
                else if (option == 4) { break; }
                else { option = 0; }
            }
            while (option != 4);
            Console.WriteLine("Thanks hava a nice day :)");
        }
    }
}