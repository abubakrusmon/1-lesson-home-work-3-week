// Task 1

// List<int> chisla = new List<int>{ 1 , 2 , 3 , 4 , 5};
// int sum = 0;
// foreach( var adado in chisla)
// {
//     sum += adado;
// }
// System.Console.WriteLine(sum);

// Task 2

// List<string> stroka = new List<string> { "hello" , "world" , "!"};
// string concat = "";
// foreach( var odnastroka in stroka)
// {
//     concat += odnastroka;
// }
// System.Console.WriteLine(concat);

// Task 3

// List<DateTime> dates = new List<DateTime>
// {
//     new DateTime(2020 , 10 , 1),
//     new DateTime(2022 , 8 , 15),
//     new DateTime(2021 , 4 , 28)
// };
// System.Console.WriteLine("The sorted dates are: ");
// dates.Sort();
// foreach( DateTime date in dates)
// {
//     System.Console.WriteLine(date.ToShortDateString());
// }

// Task 4

// List<double> ball = new List<double> { 3.5 , 2.7 , 6.9 , 1.2};
// double avarage = 0;
// int cnt = ball.Count;
// double sum = 0;
// foreach( var summa in ball)
// {
//     sum += summa;
// }
// avarage = sum/cnt;
// Console.WriteLine("The average value of all the elements in the list is: " + avarage);


// Task 5

// List<int> numbers = new List<int> { 1 , 2 , 3 , 4 , 5};
// List<int> evenNumbers = numbers.FindAll(n => n%2==0);
// Console.WriteLine("The filtered numbers are:");
// foreach(int number in evenNumbers)
// {
//     Console.Write(number + " ");
// };

// Task 7

// List<string> items = new List<string> { "apple" , "banana" , "cherry"};
// items.Remove("banana");
// Console.WriteLine("List after removal:");
// foreach(var item in items)
// {
//     System.Console.Write(item + " ");
// }


// Task 8

// List<string> items = new List<string> { "apple" , "banana" , "cherry"};
// bool found = items.Contains("banana");
// Console.WriteLine("Is the element found? " + found);

// Task 9

// using System.ComponentModel;

// List<int> numbers = new List<int>();
// numbers.AddRange( 1 , 2 ,3 ,20 ,30);
// foreach( var nnumber in numbers)
// {
//     System.Console.Write(nnumber + " ");
// }

// Task 10 

// Random chisla = new  Random();
// List<int> numbers = new List<int>();
// int cnt = 10;
// for(int i = 0 ; i < cnt ; i++)
// {
//     numbers.Add(chisla.Next(1,1000));
// }
// foreach(var number in numbers)
// {
//     System.Console.Write(number + " ");
// }