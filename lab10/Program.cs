//уровень Базовый 6 вариант
Console.WriteLine("Введите количество минут:");
double m = double.Parse(Console.ReadLine()!);
Console.WriteLine("Введите количество секунд:");
double s = double.Parse(Console.ReadLine()!);
Time time = new Time(m, s);
time.Print();

Console.Write("Введите скорость объекта наблюдения в м/с:");
double с = double.Parse(Console.ReadLine()!);
FlyBody flyBody = new FlyBody(m, s, с);
flyBody.Print();

class Time
{
     double minut;
    public double Minut
    {
        get { return minut; }
        set { if (value > 0) minut = value; }
    }
     double second;
    public double Second
    {
        get { return second; }
        set { if (value > 0) second = value; }
    }
    public Time(double _m, double _s)
    {
        Minut = _m;
        Second = _s;
    }
    private double secondInTime()
    {
        return minut * 60 + second;
    }
    public void Print()
    {
        Console.WriteLine($"Количество: минут {minut} и секунд {second}, общее количество секунд {secondInTime()}");
    }
}

class FlyBody : Time
{
    private double speed;
    public double Speed
    {
        get { return speed; }
        set { if (value > 0) speed = value; }
    }
    public FlyBody(double _m, double _s, double _c) : base(_m, _s)
    {
        Speed = _c;
    }
    private double distance()
    {
        return speed*(Minut*60+Second);
    }
    public new void Print()
    {
        base.Print();
        Console.WriteLine($"Растояние, пройденное объектом наблюдения:{distance():F2} метров ");
    }
}