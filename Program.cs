// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");

// // if else
// int score = 50;

// if (score >= 90)
// {
//     Console.WriteLine("Nilai: A");
// }
// else if (score >= 80)
// {
//     Console.WriteLine("Nilai: B");
// }
// else
// {
//     Console.WriteLine("Nilai: C");
// }

//switch case
// switch (day)
// {
//     case "Mon": Console.WriteLine("start!");break;
//     case "fri": Console.WriteLine("weekend soon!!"); break;
//     default: Console.WriteLine("midweek");
// }

// for (int i = 1; i <= 5; i++)
//     Console.WriteLine(i);


// int = 0;
// while (n < 3)
// {
//     Console.WriteLine("repeat");
//     n++;
// }


// string[] names = {"ana","ben","cleo"};
//     foreach (var name is names)
//         Console.WriteLine(name);

//fizbuzz

for (int i = 1; i <= 100; i++)
{
    if (i % 3 == 0 && i % 5 == 0)
    {
        Console.WriteLine("FizzBuzz");
    }
    else if (i % 3 == 0)
    {
        Console.WriteLine("Fizz");
    }
    else if (i % 5 == 0)
    {
        Console.WriteLine("Buzz");
    }
    else
    {
        Console.WriteLine(i);
    }
}


