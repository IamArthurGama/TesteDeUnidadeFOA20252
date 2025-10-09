using Bank;


Customer customer1 = new Customer("John Doe");
BankAccount account1 = new BankAccount(customer1, -1);

Console.WriteLine($"O nome do cliente da conta 1 é: {account1.Customer.Name}");

Console.WriteLine($"O saldo do cliente da conta 1 é: {account1.Balance}");

