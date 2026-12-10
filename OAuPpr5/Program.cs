Console.WriteLine("Первое задание, проверка больше ли число b чем a");
Console.WriteLine("while");
int a = Convert.ToInt32(Console.ReadLine()); 
int b = Convert.ToInt32(Console.ReadLine());
while(a < b)
{
    a *= 2; // сначало проверит условие, а потом удвоет
    Console.WriteLine(a);
}
Console.WriteLine("do/while");
int c = Convert.ToInt32(Console.ReadLine());
int d = Convert.ToInt32(Console.ReadLine());
do
{
    c *= 2;// выведет удвоенное число, а только потом проверит условие
    Console.WriteLine(c);
}  while(c < d);

Console.WriteLine("Второе задание");
int c1 = Convert.ToInt32(Console.ReadLine());
int i = 1;
while(c1 > i)
{
    Console.WriteLine(i);
    i *= 2;
}

Console.WriteLine("Третье задание");
int x = 0;
int y = 1;
int w = Convert.ToInt32(Console.ReadLine());
int k = 0;
while (w > k)
{
    Console.WriteLine(x);
    x += y;
    Console.WriteLine(y);
    y += x;
    k++;
}

