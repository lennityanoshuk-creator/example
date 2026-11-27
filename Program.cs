

/*
У мові програмування C# змінні використовуються для зберігання інформації
Кожна змінна має свій тип даних.Наприклад,int-цілі числа,double -дробові числа,string-текст, char-один символ,bool-true або false

Для виконання математичних дій використовують арифметичні оператори: +, -, *, /, %, ++, --
Умовні оператори if, else if та else допомагають перевіряти умови та виконувати різні команди.Для порівняння використовують ==, !=, >, <, >=, <=

Також є логічні оператори && (І) та || (АБО). Вони допомагають перевіряти декілька умов одночасно
*/
using System;
using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Як вас звати?");
string name = Console.ReadLine();

Console.WriteLine("Скільки вам років?");
int age = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Привіт, " + name);

if (age < 18)
{
    Console.WriteLine("Ви ще неповнолітні");
}
else
{
    Console.WriteLine("Ви повнолітні");
}

