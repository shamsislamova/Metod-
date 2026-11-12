using System.ComponentModel.Design;
using System.Globalization;

Console.WriteLine("Hello, World!");
 void PrintBookLabel(string bookName, string author)
{
    Console.WriteLine(bookName);
    Console.WriteLine(author);
}

string CreateBookLabel(string bookName, string author)
{
    return  bookName + "\n" + author;
}

void PrintOrderTotal (decimal price, int count)
{
    decimal total = price * count;
    Console.WriteLine(total);
}

 decimal CalculateTotal ( decimal price, int count)
{
    return price * count;
}

void PrintSavingsPlan (int days,decimal dailyAmount)
{
    decimal total = 0;
    for (int day = 1; day <= days; day++)
    {
        total += dailyAmount;
        Console.WriteLine($"Gun {day}:{total}");
    }

}

string CreateSavingsPlan ( int days,decimal dailyAmount)
{
    decimal total = 0;
    string plan = "";
    for (int day = 1; day <= days; day++)
    {
        total += dailyAmount;
        plan += ($"Gun {day}: {total}");
    }
    return plan;
}

void PrintPasswordResult(string password)
{
    bool hasDigit = false;
    foreach (char c in password)
    {
        if (char.IsDigit(c))
        {
            hasDigit = true;
            break;
        }
    }
    if (password.Length >= 8 && hasDigit) 
    {
        Console.WriteLine("Sifre uygundur.");
    }
    else
    {
        Console.WriteLine("Sifre uygun deyil.");
    }
}

bool IsValidPassword (string password)
{
    if ( password.Length < 8)
    {
        return false;
    }
    foreach (char c in password)
    {
        if (char.IsDigit(c))
        {
            return true;
        }

    }
    return false;

}

decimal GetTicketPrice(int age)
{
    if (age <12)
    {
        return 4m;
    }
    else if (age<=64)
    {
        return 8m;
    }
    else
    {
        return 6m;
    }
}

decimal CalculateGroupTotal(int[]ages)
{
    decimal total= 0;
    foreach (int age in ages)
        total += GetTicketPrice(age);
    return total;
}

void PrintReceipt(int[]ages)
{
    int count = ages.Length;
    decimal total = 0;
    foreach (int age in ages)
    {
        if (age < 12)
        {
            total += 4;
        }
        else if (age <= 64)
        {
            total += 8;
        }
        else
        {
            total += 6;
        }
    }
    Console.WriteLine(count);
    Console.WriteLine(total);
}

void PrintAvarage (int[]numbers)
{
    int count = numbers.Length;
    double total = 0;
    foreach (int number in numbers)
    {
        total += number;
    }
    double avarage = total / count;
    Console.WriteLine(avarage);
}

double CalculateAverage(int[]numbers)
{
    int count = numbers.Length;
    double total = 0;
    foreach( int number in numbers)
    {
        total += number;
    }
    double result = total / count;
    return result;
}

void PrintWithNegativesReplaced(int[]numbers)
{
    for (int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] < 0)
        {
            numbers[i] = 0;
        }
        Console.Write(numbers[i] + " ");
    }
    Console.WriteLine();
}

 int[] ReplaceNegativesWithZero(int[]numbers)
{
    int[] result = new int[numbers.Length];
    for (int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] < 0)
        {
            result[i] = 0;
        }
        else
        {
            result[i] = numbers[i];
        }
     }
    return result;
}

void PrintTemperatureChanges(int[]numbers)
{
    if (numbers.Length < 2)
    {
        Console.WriteLine("En azi 2 gunun temperaturu olmalidir.");
        return;
    }
    for (int i = 1; i < numbers.Length; i++)
    {
        int diff = numbers[i] - numbers[i - 1];
        Console.WriteLine(diff + " ");
    }
}

int[] GetTemperatureChanges(int[]numbers)
{
    int[] result = new int[numbers.Length - 1];
    for(int i=1;i<numbers.Length;i++)
    {
        result[i-1] = numbers[i] - numbers[i - 1];
    }
    return result;
}


