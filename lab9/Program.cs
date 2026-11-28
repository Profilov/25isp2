//уровень Базовый 6 вариант
Console.WriteLine("Введите количество минут:");
double m = double.Parse(Console.ReadLine()!);
Console.WriteLine("Введите количество секунд:");
double s = double.Parse(Console.ReadLine()!);
Time time = new Time(m, s);
time.Print();
class Time
{
    private double minut;
    public double Minut
    {
        private get { return minut; }
        set { if (value > 0) minut = value; }
    }
    private double second;
    public double Second
    {
        private get { return second; }
        set { if (value > 0) second = value; }
    }
    public Time(double _m, double _s)
    {
        Minut = _m;
        Second = _s;
    }
    private double secondInTime()
    {
        return minut*60+second;
    }
    public void Print()
    {
        Console.WriteLine($"Количество: минут {minut} и секунд {second}, общее количество секунд {secondInTime()}");
    }
}