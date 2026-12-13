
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
enum Weather { Sunny, Cloudy, Rainy, Snowy }
enum Difficulty { Easy, Normal, Hard }