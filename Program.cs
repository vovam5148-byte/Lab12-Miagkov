
Weather weather = Weather.Sunny;
Console.WriteLine(weather);
Console.WriteLine((int)weather);
// Sunny = 0, Cloudy = 1, Rainy = 2, Snowy = 3.
// Числа даются автоматически по порядку, начиная с 0.


Weather[] allWeather = [Weather.Sunny, Weather.Cloudy, Weather.Rainy, Weather.Snowy];

foreach (Weather w in allWeather) {
    switch (w) {
        case Weather.Sunny:
            Console.WriteLine("Возьми солнечные очки");
            break;
        case Weather.Cloudy:
            Console.WriteLine("Возьми кофту");
            break;
        case Weather.Rainy:
            Console.WriteLine("Возьми зонт");
            break;
        case Weather.Snowy:
            Console.WriteLine("Надень тёплую куртку");
            break;
    }
}


int? age = null;
double? temperature = null;
Console.WriteLine(age.HasValue);
Console.WriteLine(temperature.HasValue);

age = 18;
temperature = 21.5;
Console.WriteLine(age.HasValue);
Console.WriteLine(temperature.HasValue);
Console.WriteLine(age.Value);
Console.WriteLine(temperature.Value);

age = null;
temperature = null;
Console.WriteLine(age ?? 18);
Console.WriteLine(temperature ?? 20.0);

Console.Write("Введите возраст: ");
int? userAge = ReadNumber();
Console.WriteLine(userAge?.ToString() ?? "Возраст не указан");


Console.Write("Сложность (Easy/Normal/Hard): ");

if (Enum.TryParse<Difficulty>(Console.ReadLine(), true, out Difficulty difficulty) && Enum.IsDefined(difficulty)) {
    Console.WriteLine($"Выбран уровень: {difficulty}");
} else {
    Console.WriteLine("Некорректный ввод");
}

int? ReadNumber() {
    if (int.TryParse(Console.ReadLine(), out int value)) {
        return value;
    }
    return null;
}


Console.Write("Имя: ");
string name = Console.ReadLine()!;

Console.Write("Класс (Warrior/Mage/Archer): ");
HeroClass? heroClass = null;

if (Enum.TryParse<HeroClass>(Console.ReadLine(), true, out HeroClass parsed) && Enum.IsDefined(parsed)) {
    heroClass = parsed;
} else {
    Console.WriteLine("Такого класса нет");
}

Console.Write("Возраст: ");
int? heroAge = ReadNumber();
Console.Write("Победы: ");
int? wins = ReadNumber();
double? bonus = 1.5; // для проверки замените на null

Console.WriteLine("=== Персонаж ===");
Console.WriteLine($"Имя: {name}");
Console.WriteLine($"Класс: {heroClass?.ToString() ?? "не выбран"}");
Console.WriteLine($"Описание: {GetDescription(heroClass)}");
Console.WriteLine($"Возраст: {heroAge?.ToString() ?? "не указан"}");
Console.WriteLine($"Побед: {wins ?? 0}");

if (bonus.HasValue) {
    Console.WriteLine($"Бонус: {bonus.Value}");
}

// === Методы ===
int? ReadNumber() {
    if (int.TryParse(Console.ReadLine(), out int value)) {
        return value;
    }
    return null;
}

string GetDescription(HeroClass? hero) {
    switch (hero) {
        case HeroClass.Warrior: return "Сражается в ближнем бою";
        case HeroClass.Mage: return "Использует магию";
        case HeroClass.Archer: return "Стреляет из лука";
        default: return "Нет описания";
    }
}

// === Enum ===
enum Weather { Sunny, Cloudy, Rainy, Snowy }
enum Difficulty { Easy, Normal, Hard }
enum HeroClass { Warrior, Mage, Archer }