PrintHeader();
PrintHeader();
Console.WriteLine("Основная часть программы");
PrintFooter();

void PrintHeader()
{
    Console.WriteLine("^_^");
    Console.WriteLine("Лабораторная работа №13");
    Console.WriteLine("0_0");
}

void PrintFooter()
{
    Console.WriteLine(">_<");
    Console.WriteLine("Дата формирования отчёта: 3 декабря 2026 года");
    Console.WriteLine("Конец программы");
    Console.WriteLine("X_X");
}


void PrintStudentCard(string name, int age, string group)
{
    Console.WriteLine($"Студент: {name}, возраст: {age}, группа: {group}");
}

PrintStudentCard("Егор", 18, "ПКС-21");
PrintStudentCard("Валерия", 17, "ПКС-22");



double CalculateScholarship(double baseAmount, double bonusPercent)
{
    return baseAmount + baseAmount * bonusPercent / 100;
}

bool IsEligibleForBonus(double averageGrade)
{
    return averageGrade >= 4.5;
}

double averageGrade = 4.6;

if (IsEligibleForBonus(averageGrade))
{
    double result = CalculateScholarship(2000, 15);
    Console.WriteLine($"Стипендия с надбавкой: {result}");
}
else
{
    double result = CalculateScholarship(2000, 0);
    Console.WriteLine($"Стипендия без надбавки: {result}");
}



double CalculateAverageGrade(int[] grades)
{
    int sum = 0;
    foreach (int grade in grades)
    {
        sum += grade;
    }
    return (double)sum / grades.Length;
}

int CountFives(int[] grades)
{
    int count = 0;
    foreach (int grade in grades)
    {
        if (grade == 5)
        {
            count++;
        }
    }
    return count;
}

int[] grades = { 4, 5, 3, 5, 4 };

double average = CalculateAverageGrade(grades);
int fives = CountFives(grades);

Console.WriteLine($"Средний балл: {average}");
Console.WriteLine($"Количество пятёрок: {fives}");


PrintDivider();
Console.WriteLine("Список группы ПКС-21");
PrintDivider();
Console.WriteLine("Лабораторная работа №13");
PrintDivider();

void PrintDivider()
{
    Console.WriteLine("====================");
}



PrintPerson("Мария", 19);
PrintPerson("Дмитрий", 21);
PrintPerson("Полина", 18);

void PrintPerson(string name, int age)
{
    Console.WriteLine($"{name} ({age} лет) — студент группы");
}



Console.Write("Введите свою фамилию: ");
string surname = Console.ReadLine()!.Trim();

if (string.IsNullOrEmpty(surname)) {
    Console.WriteLine("Фамилия не введена. Завершение работы.");
    return;
}

Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);

var assigned = Enumerable.Range(1, 10)
    .OrderBy(_ => rnd.Next())
    .Take(2)
    .OrderBy(x => x)
    .ToList();

Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");



Console.Write("Введите первую строку: ");
string first = Console.ReadLine()!;

Console.Write("Введите вторую строку: ");
string second = Console.ReadLine()!;

PrintSeparator();
Console.WriteLine(first);
PrintSeparator();
Console.WriteLine(second);
PrintSeparator();

void PrintSeparator()
{
    Console.WriteLine("* * * * * * * * * *");
}



Console.Write("Введите слово: ");
string word = Console.ReadLine()!;

if (IsPalindrome(word))
{
    Console.WriteLine("Это палиндром");
}
else
{
    Console.WriteLine("Это не палиндром");
}

bool IsPalindrome(string word)
{
    string lower = word.ToLower();
    int left = 0;
    int right = lower.Length - 1;

    while (left < right)
    {
        if (lower[left] != lower[right])
        {
            return false;
        }
        left++;
        right--;
    }
    return true;
}