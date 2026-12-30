// trying to make a function

int coins = 0;
Console.WriteLine("Please, insert your income, from 25 to 100");
int income = Convert.ToInt32(Console.ReadLine());

if (income > 100)
{
    while (income > 100)
    {
        income = Convert.ToInt32(Console.ReadLine());
        if (income <= 100)
        {
            break;
        }
    }
}

// random income and giving coins

Random random = new Random();
int random_income = random.Next(0, income);
bool bonus = random.Next(2) == 1;
int bonus_coins = 0;

if (bonus == true)
{
    bonus_coins = 200;
    coins += bonus_coins;
    Console.WriteLine("You received a bonus.");
}
else
{
    Console.WriteLine("You dont deserve a bonus.");
}

for (int i = 0; i < 5; i++)
{
    coins += random_income;
    Console.WriteLine($"Your current amount of coins: {coins}");
}
