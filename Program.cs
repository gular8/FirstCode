// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

//Console.WriteLine("-----1-----");
//string text = "gular@gmail.com";
//void EmailCheck(string email)
//{
//       if (email.Contains('@', StringComparison.OrdinalIgnoreCase)  && email.EndsWith(".com"))
//        {
//            Console.WriteLine("Correct Email");
//        }
//       else
//            Console.WriteLine("Email-i duzgun tertib edin");
//}
//EmailCheck(text);

//Console.WriteLine("-----2-----");

//string text = "Salam men bakalavr 1-ci kurs telebesiyem";
//string ReplaceWordInSentence(string sentence)
//{
//    string newWord = " ";
//    newWord += text.Replace("bakalavr", "master", StringComparison.OrdinalIgnoreCase);
//    return newWord;

//}
//Console.WriteLine(ReplaceWordInSentence(text));


//Console.WriteLine("-----3-----");

//string name = "Gular";
//string surname = "Hamzayeva";
//string CombineNameSurname(string ad, string soyad)
//{
//    string newName = "";
//    if(ad.Length >= 3  && soyad.Length >= 3)
//    {
//        newName += String.Join("",name.Substring(0,3), surname.Substring(0,3).ToLowerInvariant());
//    }
//    else
//        Console.WriteLine("Ad ve ya soyad qisadir");
//    return newName;
//}
//Console.WriteLine(CombineNameSurname(name, surname));


//Console.WriteLine("-----4-----");

//int[] nums = [3, 7, 3, 9, 7, 5, 3];
//int[] RemoveRepeatedNumbers(int[] arr)
//{
//    int[] removed = [];

//    for (int i = 0; i < arr.Length; i++)
//    {
//        bool alreadyExists = false;

//        for (int j = 0; j < removed.Length; j++)
//        {
//            if (arr[i] == removed[j])
//            {
//                alreadyExists = true;
//                break;
//            }
//        }

//        if (!alreadyExists)
//        {
//            Array.Resize(ref removed, removed.Length + 1);
//            removed[removed.Length - 1] = arr[i];
//        }
//    }

//    return removed;
//}
//int[] ints = RemoveRepeatedNumbers(nums);

//foreach (int i in ints)
//{
//    Console.WriteLine(i);
//}




//Console.WriteLine("-----5-----");
//int[] nums = {5, -3, 8, -1, 12, -7};

//int[] ChaneNegativeIntoZero(int[] arr)
//{
//    int[] ededler = new int[nums.Length];

//    for (int i = 0; i < arr.Length; i++)
//    {

//            if( arr[i] < 0)
//            {
//                ededler[i] = 0;
//            }
//            else
//                Console.WriteLine(".");

//    }

//    return ededler;
//}
//int[] ints = ChaneNegativeIntoZero(nums);

//foreach (int i in ints)
//{
//    Console.WriteLine(i);
//}


//Console.WriteLine("-----6-----");
