using System.Collections.Generic;

List<string> predmety = new List<string> { "C#", "Python", "Базы данных", "SQL", "HTML" };

Console.WriteLine(string.Join(", ", predmety));
Console.WriteLine("Количество элементов: " + predmety.Count);


Console.WriteLine();
List<string> pokupki = new List<string> { "Хлеб", "Молоко", "Сыр" };

pokupki.Add("Яблоки");
pokupki.Add("Вода");

Console.WriteLine(string.Join(", ", pokupki));
Console.WriteLine("Количество товаров: " + pokupki.Count);


Console.WriteLine();
List<int> nomera = new List<int> { 10, 20, 30, 40, 50 };

Console.WriteLine("Первый элемент: " + nomera[0]);
Console.WriteLine("Последний элемент: " + nomera[nomera.Count - 1]);

nomera[2] = 99;

Console.WriteLine(string.Join(", ", nomera));
Console.WriteLine("Количество: " + nomera.Count);


Console.WriteLine();
List<int> chisla = new List<int> { 4, 7, 12, 5, 18, 9 };

foreach (int n in chisla)
{
    Console.WriteLine(n);
}

for (int i = 0; i < chisla.Count; i++)
{
    Console.WriteLine(i + ": " + chisla[i]);
}


Console.WriteLine();
List<string> dela = new List<string>
{
    "Купить продукты",
    "Сделать домашнее задание",
    "Подготовить презентацию",
    "Отправить файл"
};

dela.Remove("Подготовить презентацию");
dela.RemoveAt(0);

Console.WriteLine(string.Join(", ", dela));
Console.WriteLine("Количество: " + dela.Count);


Console.WriteLine();
List<string> igry = new List<string> { "Minecraft", "Terraria", "Stardew Valley", "Portal" };

Console.WriteLine("Есть Terraria: " + igry.Contains("Terraria"));
Console.WriteLine("Есть GTA: " + igry.Contains("GTA"));
Console.WriteLine("Индекс Portal: " + igry.IndexOf("Portal"));
Console.WriteLine("Индекс GTA: " + igry.IndexOf("GTA"));


Console.WriteLine();
List<int> rezultaty = new List<int> { 72, 45, 90, 63, 81, 54 };

Console.WriteLine("Исходный список:");
Console.WriteLine(string.Join(", ", rezultaty));

rezultaty.Sort();

Console.WriteLine("По возрастанию:");
Console.WriteLine(string.Join(", ", rezultaty));

rezultaty.Reverse();

Console.WriteLine("По убыванию:");
Console.WriteLine(string.Join(", ", rezultaty));


Console.WriteLine();
List<string> spisok8 = new List<string> { "Хлеб", "Молоко", "Сыр" };

spisok8.Add("Яблоки");
spisok8.Insert(1, "Бананы");

if (spisok8.Contains("Молоко"))
{
    Console.WriteLine("Молоко есть в списке");
}

if (spisok8.Contains("Сыр"))
{
    spisok8.Remove("Сыр");
}

spisok8.Sort();

Console.WriteLine(string.Join(", ", spisok8));
Console.WriteLine("Количество товаров: " + spisok8.Count);


Console.WriteLine();
// задание А
List<string> filmy = new List<string> { "Интерстеллар", "Начало", "Матрица" };

filmy.Add("Гладиатор");
filmy.Add("Побег из Шоушенка");

Console.WriteLine("Количество фильмов: " + filmy.Count);
Console.WriteLine(string.Join(", ", filmy));


Console.WriteLine();
// задание Б
List<string> tovary = new List<string> { "Хлеб", "Молоко", "Сыр", "Яблоки" };

tovary.Remove("Молоко");

Console.WriteLine(string.Join(", ", tovary));
Console.WriteLine("Количество элементов: " + tovary.Count);


Console.WriteLine();
// вариант 1
List<string> knigi = new List<string>
{
    "Мастер и Маргарита",
    "Преступление и наказание",
    "Капитанская дочка"
};

knigi.Add("Евгений Онегин");
knigi.Add("Война и мир");

Console.WriteLine(string.Join(", ", knigi));
Console.WriteLine("Количество книг: " + knigi.Count);


Console.WriteLine();
// вариант 2
List<string> zadachi = new List<string>
{
    "Сделать отчёт",
    "Подготовить презентацию",
    "Отправить работу"
};

zadachi.Insert(1, "Проверить результат");

Console.WriteLine(string.Join(", ", zadachi));
Console.WriteLine("Количество: " + zadachi.Count);