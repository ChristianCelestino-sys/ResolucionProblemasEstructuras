using System;
using System.Collections.Generic;

namespace LinearStructuresProblem
{
    class Bank
    {
        private Queue<string> customerQueue;
        private List<string> servedCustomers;
        private Stack<string> operationHistory;

        public Bank()
        {
            customerQueue = new Queue<string>();
            servedCustomers = new List<string>();
            operationHistory = new Stack<string>();
        }

        public void AddCustomer(string name)
        {
            customerQueue.Enqueue(name);
            operationHistory.Push("Customer added: " + name);
        }

        public void ServeCustomer()
        {
            if (customerQueue.Count > 0)
            {
                string customer = customerQueue.Dequeue();
                servedCustomers.Add(customer);
                operationHistory.Push("Customer served: " + customer);
            }
            else
            {
                Console.WriteLine("No customers in the queue.");
            }
        }

        public void ShowStatus()
        {
            Console.WriteLine("\nCustomers waiting:");
            foreach (var c in customerQueue)
                Console.WriteLine(c);

            Console.WriteLine("\nCustomers served:");
            foreach (var c in servedCustomers)
                Console.WriteLine(c);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Bank bank = new Bank();

            bank.AddCustomer("Alice");
            bank.AddCustomer("Bob");
            bank.AddCustomer("Charlie");

            bank.ServeCustomer();
            bank.ServeCustomer();

            bank.ShowStatus();

            Console.WriteLine("\nProgram finished. Press any key to exit...");
            Console.ReadKey();
        }
    }
}
