// 1.
// string c=Console.ReadLine();
// Console.WriteLine(c+" "+c);

// 2.
// string a=Console.ReadLine();
// string b=Console.ReadLine();
// Console.Write("Студент: "+a+" "+b);

// 3.
// string a=Console.ReadLine();
// string b=Console.ReadLine();
// Console.WriteLine($"Советую сыграть в {a} - это отличная игра в жанре {b}!");

// 4.
// string a=Console.ReadLine();
// Console.WriteLine("*********");
// Console.WriteLine($"*  {a}  *");
// Console.WriteLine("*********");

// 5.
// int a=Convert.ToInt32(Console.ReadLine());   
// Console.WriteLine($"Предыдущее:{a-1},Следующее:{a+1}");

// 6.
// int a=int.Parse(Console.ReadLine());
// Console.WriteLine($" В 2026 году вам исполнится {2026-a} лет.");

// 7.
// int a=int.Parse(Console.ReadLine());
// int b=int.Parse(Console.ReadLine());
// Console.WriteLine($"Каждому достанется по {a/b} куска");

// 8.
// int a=int.Parse(Console.ReadLine());
// Console.WriteLine($"В {a} часах: {a*60} минут или {a*60*60} секунд.");

// 9.
// double a=double.Parse(Console.ReadLine());
// int b=int.Parse(Console.ReadLine());
// Console.WriteLine($"Итого к оплате: {a*b}");

10.
int a=Convert.ToInt32(Console.ReadLine());
int b=Convert.ToInt32(Console.ReadLine());
int temp=a;
a=b;
b=temp;
Console.WriteLine($"Теперь a = {a}, a b={b}");
