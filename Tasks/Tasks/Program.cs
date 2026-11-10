// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
//---------------1-------------
//int a = Convert.ToInt32(Console.ReadLine());
//int b = Convert.ToInt32(Console.ReadLine());

//Console.WriteLine((a + b));

//Console.WriteLine("-----------------------------------------------");
//--------------2-------------
//int l = Convert.ToInt32(Console.ReadLine());
//int w = Convert.ToInt32(Console.ReadLine());
//int p = 2 * (l + w);
//int s = l * w;
//Console.WriteLine(p);
//Console.WriteLine(s);

//Console.WriteLine("-----------------------------------------------");
//--------------3-------------
//int a = Convert.ToInt32(Console.ReadLine());
//int t = a%10;
//int o = (a / 10) % 10;
//int y = a / 100;
//Console.WriteLine(t+o+y);

//Console.WriteLine("-----------------------------------------------");
//--------------4-------------
//int a = Convert.ToInt32(Console.ReadLine());
//if ( a % 3 == 0 && a % 7 == 0)
//{
//    Console.WriteLine("Eded qaliqsiz bolunur");
//}
//else Console.WriteLine("Bolunmur");

Console.WriteLine("-----------------------------------------------");
//--------------5--------------
//int n = Convert.ToInt32(Console.ReadLine());
//int m = Convert.ToInt32(Console.ReadLine());
//if (n % 2 == 0 && m % 2 == 0)
//{
//    Console.WriteLine(n+m);
//}
//else Console.WriteLine("Her 2 eded cut deyil");

//Console.WriteLine("-----------------------------------------------");
//--------------6--------------
//int n = Convert.ToInt32(Console.ReadLine());
//int m = Convert.ToInt32(Console.ReadLine());
//int count = 0;
//if (n > 0) {
//    for (int i = n+1; i < m; i++)
//    {
//        if (i % 2 != 0)
//        {
//            count++;
//        }
//        else
//            Console.WriteLine("tek eded yoxdur");
//    }
//    Console.WriteLine(count);

//}
//else
// Console.WriteLine("musbet eded daxil edin" );

//Console.WriteLine("-----------------------------------------------");
//--------------7--------------
//int n = Convert.ToInt32(Console.ReadLine());
//if (n % 2 == 0 && n % 5 == 0){
//    Console.WriteLine("Eded qaliqsiz bolunur");
//}
//else Console.WriteLine("Bolunmur");

//Console.WriteLine("-----------------------------------------------");
//--------------8--------------
//int n = Convert.ToInt32(Console.ReadLine());
//int m = Convert.ToInt32(Console.ReadLine());
//if (n % 2 != 0 && m % 2 != 0)
//{
//    Console.WriteLine(n*m);
//}
//else
//    Console.WriteLine("Her iki eded tek deyil");

//Console.WriteLine("-----------------------------------------------");
//--------------9--------------
//int n = Convert.ToInt32(Console.ReadLine());
//int m = Convert.ToInt32(Console.ReadLine());
//int sum = 0;
//if (n > 0)
//{
//    for (int i = n + 1; i < m; i++)
//    {
//        if (i % 2 == 0)
//        {
//            sum += i;
//        }
//    }
//    Console.WriteLine(sum);
//}
//else
//{
//    Console.WriteLine("n sıfırdan böyük olmalıdır");
//}

Console.WriteLine("---------------------------------------------------------------------------------------------");
//--------------10--------------
//int product = Convert.ToInt32(Console.ReadLine());
//int customer = Convert.ToInt32(Console.ReadLine());
//if (customer > product)
//{
//    Console.WriteLine(customer - product);
//}
//else if(customer < product)
//	{
//    Console.WriteLine(product-customer);
//	}
//else
//    Console.WriteLine("Mebleg tamdir");

//Console.WriteLine("-----------------------------------------------");
//--------------11--------------
//int yas = Convert.ToInt32(Console.ReadLine());
//if(yas > 0)
//{
//    if (yas < 12)
//    {
//        Console.WriteLine("Bilet 5 AZN");
//    }
//    else
//    {
//        Console.WriteLine("Bilet 8 AZN");

//    }
//    }
//    else
//    {
//    Console.WriteLine("Musbet yas daxil edin");
//    }

//Console.WriteLine("-----------------------------------------------");
//--------------12--------------
//int score = Convert.ToInt32(Console.ReadLine());
//if (score >= 0 && score <= 100)
//{
//    if(score >= 51)
//    {
//        Console.WriteLine("KECDINIZ :)");
//    }
//    else Console.WriteLine("KESILDINIZ :/");
//}
//else
//    Console.WriteLine("Duzgun score daxil edin");

//Console.WriteLine("-----------------------------------------------");
//--------------13--------------
//int price = Convert.ToInt32(Console.ReadLine());
//if (price >= 50)
//{
//    Console.WriteLine("Catdirilma pulsuzdur");
//}
//else Console.WriteLine(price + 5);

//Console.WriteLine("-----------------------------------------------");
//--------------14--------------
//int n = Convert.ToInt32(Console.ReadLine());
//if(n > 0)
//{
//    Console.WriteLine("Musbetdir");
//}
// else if(n == 0){
//    Console.WriteLine("Sifirdir");
//}
//else
//{
//    Console.WriteLine("Menfidir");
//}

//Console.WriteLine("-----------------------------------------------");
//--------------15--------------
//int n=Convert.ToInt32(Console.ReadLine());
//for (int i = 1; i <= n; i++)
//{
//    Console.WriteLine(i);
//}

//Console.WriteLine("-----------------------------------------------");
//--------------16--------------
//int n = Convert.ToInt32(Console.ReadLine());
//int cem = 0;
//for (int i = 1; i <= n; i++)
//{
//    cem += i;
//}
//Console.WriteLine(cem);

//Console.WriteLine("-----------------------------------------------");
//--------------17--------------
//int n=Convert.ToInt32(Console.ReadLine());
//int hasil = 1;
//for (int i = 1; i <= 10; i++)
//{
//    Console.WriteLine(hasil = n * i);
//}

//Console.WriteLine("-----------------------------------------------");
//--------------18--------------
//int[] days = new int[Convert.ToInt32(Console.ReadLine())];
//for(int i = 0; i < days.Length; i++)
//{
//    days[i] = Convert.ToInt32(Console.ReadLine());
//}
//int cem = 0;
//for (int i = 0; i < days.Length; i++)
//{
//    cem += days[i];
//}
//Console.WriteLine(cem);

//Console.WriteLine("-----------------------------------------------");
//--------------19--------------
//int n = Convert.ToInt32(Console.ReadLine());
//if (n > 0)
//{
//    for(int i = n; i > 0; i--)
//    {
//        Console.WriteLine(i);
//    }
//}

//Console.WriteLine("-----------------------------------------------");
//--------------20--------------
//int[] nums = new int[Convert.ToInt32(Console.ReadLine())];
//int cem = 0;
//for (int i = 0; i < nums.Length; i++)
//{
//    days[i] = Convert.ToInt32(Console.ReadLine());
//    if (nums[i] > 0)
//    {
//        cem += nums[i];
//    }
//}
//Console.WriteLine(cem);

//Console.WriteLine("-----------------------------------------------");
//--------------21--------------
//int[] score = new int[Convert.ToInt32(Console.ReadLine())];
//int fail = 0;
//int pass = 0;
//for (int i = 0; i < score.Length; i++)
//{
//    score[i] = Convert.ToInt32(Console.ReadLine());
//    if (score[i] >= 51)
//    {
//        pass++;
//    }
//    else 
//    {
//        fail++;
//    }
//}
//Console.WriteLine("Kecen telebelerin sayi: " + pass);
//Console.WriteLine("Kesilen telebelerin sayi: " + fail);

Console.WriteLine("---------------------------------------------------------------------------------------------");

//--------------22--------------
//int n=Convert.ToInt32(Console.ReadLine());
//int a = 0;
//int b = 1;
//for (int i = a; i < n; i++)
//{

//    Console.WriteLine(a + " ");
//    int c = a + b;
//    a = b;
//    b = c;
//}

//Console.WriteLine("-----------------------------------------------");
//--------------23--------------
//int n = Convert.ToInt32(Console.ReadLine());
//int ters = 0;
//if (n > 0)
//{
//    while(n > 0)
//    {
//        int num = n % 10;
//        ters = ters * 10 + num;
//        n /= 10;
//    }
//    Console.WriteLine(ters);
//}
//Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
//int n = Convert.ToInt32(Console.ReadLine());
//int ters = 0;
//for (int i = n; n>0; n/=10)
//{
//    int num = n % 10;
//    ters = ters * 10 + num;
//}
//   Console.WriteLine(ters);

//Console.WriteLine("-----------------------------------------------");
//--------------24--------------
//int[] nums = new int[Convert.ToInt32(Console.ReadLine())];
//for (int i = 0; i < nums.Length; i++)
//{
//    nums[i] = Convert.ToInt32(Console.ReadLine());
//}

//int max = nums[0];
//for (int i = 1; i < nums.Length; i++)
//{
//    if (nums[i] > max)
//    {
//        max = nums[i];
//    }
//}

//Console.WriteLine(max);

//Console.WriteLine("-----------------------------------------------");
//--------------25--------------

//int cem = 0;
//while (cem < 100)
//{
//    int n = Convert.ToInt32(Console.ReadLine());
//    cem += n;
//}

//Console.WriteLine("limit ");

//Console.WriteLine("-----------------------------------------------");
//--------------26--------------
//string password = "Code123";

//for (int i = 1; i <= 3; i++)
//{
//    Console.Write("Sifreni daxil edin: ");
//    string sifre = Console.ReadLine();

//    if (sifre == password)
//    {
//        Console.WriteLine("Giris ugurludur");
//        break;
//    }
//    else if (i == 3)
//    {
//        Console.WriteLine("Giris bloklandi");
//    }
//    else
//    {
//        Console.WriteLine("Sifre yanlisdir");
//    }
//}