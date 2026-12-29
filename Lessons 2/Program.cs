string client = "Ali";
decimal balance = 1500.00m;
int take = 786;

int n100 = take / 100;
int rest = take % 100;

int n50 = rest / 50;
rest = rest % 50;

int n20 = rest / 20;
rest = rest % 20;

int n10 = rest / 10;
rest = rest % 10;

int n1 = rest;

int notes = n100 + n50 + n20 + n10 + n1;
decimal fee = take * 0.01m;
decimal left = balance - take - fee;
bool enough = balance >= take + fee;

Console.WriteLine($" Client: {client}");
Console.WriteLine($" Take: {take}");
Console.WriteLine($" 100 x {n100}");
Console.WriteLine($" 50 x {n50}");
Console.WriteLine($"20  x {n20}");
Console.WriteLine($"10 x {n20}");
Console.WriteLine($"1 x {n1}");
Console.WriteLine($"Notes: {notes}");
Console.WriteLine($"Fee: {fee}");
Console.WriteLine($"Left in bank: {left}");
Console.WriteLine($"Enough money:{enough}");