// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

//Console.WriteLine("1-ci");
//void PrintBookLabel(string bookName, string author)
//{
//    Console.WriteLine(bookName);
//    Console.WriteLine(author);
//}
//PrintBookLabel("ABC murders", "Agatha Christi");


//string CreateBookLabel(string bookName, string author)
//{
//    return bookName + "\n" + author;
//}
//Console.WriteLine(CreateBookLabel("ABC murders", "Agatha Christi"));

using System.Security.Cryptography;

Console.WriteLine("------------------------------");


//Console.WriteLine("2-ci");
//void PrintOrderTotal(double price, int count)
//{
//    double total = price * count;
//    Console.WriteLine(total);
//}
//PrintOrderTotal(5.5, 4);


//double CalculateTotal(double price, int count)
//{
//    return  price * count;
//}
//Console.WriteLine(CalculateTotal(5.5, 5));


Console.WriteLine("------------------------------");
//Console.WriteLine("3-cu");

//void PrintSavingsPlan()
//{
//    Console.Write("Gunlerin sayini daxil edin: ");
//    int days = int.Parse(Console.ReadLine());

//    decimal[] amounts = new decimal[days];
//    decimal total = 0;

//    for (int i = 0; i < days; i++)
//    {
//        Console.Write((i + 1) + "-ci gunun meblegini daxil edin: ");
//        amounts[i] = decimal.Parse(Console.ReadLine());

//        total += amounts[i];
//    }

//    Console.WriteLine("Umumi mebleg: " + total);
//}
//PrintSavingsPlan();


//string CreateSavingsPlan()
//{
//    Console.Write("Gunlerin sayini daxil edin: ");
//    int days = int.Parse(Console.ReadLine());

//    decimal[] amounts = new decimal[days];
//    decimal total = 0;
//    string plan = "";

//    for (int i = 0; i < days; i++)
//    {
//        Console.Write((i + 1) + "-ci gunun meblegini daxil edin: ");
//        amounts[i] = decimal.Parse(Console.ReadLine());

//        total += amounts[i];
//    }

//    plan += "Umumi mebleg: " + total;

//    return plan;
//}
//Console.WriteLine(CreateSavingsPlan());


Console.WriteLine("------------------------------");
//Console.WriteLine("4-cu");
//void PrintPasswordResult(string password)
//{
//    bool hasNumber = false;

//    for (int i = 0; i < password.Length; i++)
//    {
//        if (password[i] >= '0' && password[i] <= '9')
//        {
//            hasNumber = true;
//        }
//    }

//    if (password.Length >= 8 && hasNumber)
//    {
//        Console.WriteLine("Sifre uygundur.");
//    }
//    else
//    {
//        Console.WriteLine("Sifre uygun deyil.");
//    }
//}
//PrintPasswordResult("Code1237");

//bool IsValidPassword(string password)
//{
//    bool hasNumber = false;

//    for (int i = 0; i < password.Length; i++)
//    {
//        if (password[i] >= '0' && password[i] <= '9')
//        {
//            hasNumber = true;
//        }
//    }

//    if (password.Length >= 8 && hasNumber)
//    {
//        return true;
//    }
//    else
//    {
//        return false;
//    }
//}
//Console.WriteLine(IsValidPassword("Code123"));

Console.WriteLine("------------------------------");
//Console.WriteLine("5-ci");
//void PrintReceipt(int[] ages)
//{
//    decimal total = 0;

//    for (int i = 0; i < ages.Length; i++)
//    {
//        if (ages[i] < 12)
//        {
//            total += 4;
//        }
//        else if (ages[i] <= 64)
//        {
//            total += 8;
//        }
//        else
//        {
//            total += 6;
//        }
//    }

//    Console.WriteLine("Bilet sayi: " + ages.Length);
//    Console.WriteLine("Umumi mebleg: " + total + " AZN");
//}
//PrintReceipt([12,10,18,20]);

//decimal GetTicketPrice(int age)
//{
//    if (age < 12)
//    {
//        return 4;
//    }
//    else if (age <= 64)
//    {
//        return 8;
//    }
//    else
//    {
//        return 6;
//    }
//}

//decimal CalculateGroupTotal(int[] ages)
//{
//    decimal total = 0;

//    for (int i = 0; i < ages.Length; i++)
//    {
//        total += GetTicketPrice(ages[i]);
//    }

//    return total;
//}
//Console.WriteLine(CalculateGroupTotal([10, 12, 18]));

Console.WriteLine("------------------------------");
//void PrintAverage(int[] numbers)
//{
//    int sum = 0;

//    for (int i = 0; i < numbers.Length; i++)
//    {
//        sum += numbers[i];
//    }

//    double average = (double)sum / numbers.Length;

//    Console.WriteLine(average);
//}
//PrintAverage([2, 3]);

//double CalculateAverage(int[] numbers)
//{
//    int sum = 0;

//    for (int i = 0; i < numbers.Length; i++)
//    {
//        sum += numbers[i];
//    }

//    return (double)sum / numbers.Length;
//}
//Console.WriteLine(CalculateAverage([2, 3]));


Console.WriteLine("------------------------------");

//void PrintWithNegativesReplaced(int[] numbers)
//{
//    for (int i = 0; i < numbers.Length; i++)
//    {
//        if (numbers[i] < 0)
//        {
//            numbers[i] = 0;
//        }

//        Console.Write(numbers[i] + " ");
//    }
//}
//PrintWithNegativesReplaced([-3, 5, -1, 2]);