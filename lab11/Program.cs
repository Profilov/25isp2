Console.Write("Введите Марку телефона:");
string mark = Console.ReadLine()!;
Console.Write("Введите цену телефона:");
int cost = int.Parse(Console.ReadLine()!);
Console.Write("Введите объём памяти (в мб):");
int memorycapacity = int.Parse(Console.ReadLine()!);
MobilePhone mobilePhone = new MobilePhone(mark, cost, memorycapacity);
Console.WriteLine(mobilePhone);

Console.Write("Введите Марку телефона:");
mark= Console.ReadLine()!;
Console.Write("Введите цену телефона:");
cost = int.Parse(Console.ReadLine()!);
Console.Write("Введите объём памяти (в мб):");
memorycapacity = int.Parse(Console.ReadLine()!);
Console.Write("Введите количество SIM карт:");
int quantitySimCard = int.Parse(Console.ReadLine()!);
SuperMillitary superMillitary = new SuperMillitary(mark, cost, memorycapacity, quantitySimCard);
Console.WriteLine(superMillitary);

class MobilePhone
{
    public string? Marka { get; set; }
    private int cost;
    public int Cost
    {
        get { return cost; }
        set
        {
            if (value >= 0) cost = value;
        }
    }
    private int memorycapacity;
    public int Memorycapacity
    {
        get { return memorycapacity; }
        set
        {
            if (value >= 0) memorycapacity = value;
        }
    }
    public MobilePhone(string marka, int _cost,
        int _memorycapacity)
    {
        Marka = marka;
        Cost = _cost;
        Memorycapacity = _memorycapacity;
    }
    protected virtual double Effect()
    {
        return (double)Memorycapacity /Cost ;
    }

    public override string? ToString()
    {
        return $"Марка:{Marka}, Цена:{Cost}," +
            $" Объём памяти: {Memorycapacity}, эффективность {Effect():F2}";
    }
}

class SuperMillitary : MobilePhone
{
    private int quantitySimCard;
    public int QuantitySimCard
    {
        get { return quantitySimCard; }
        set
        {
            if (value >= 0) quantitySimCard = value;
        }
    }
    public SuperMillitary(string mark, int _cost,
        int _memorycapacity, int _quantitySimCard) :
        base(mark, _cost, _memorycapacity)
    {
        QuantitySimCard = _quantitySimCard;
    }

    public override string? ToString()
    {
        return $"Марка:{Marka}, Цена:{Cost}," +
            $" Объём памяти: {Memorycapacity}, эффективность {Effect():F2}";
    }

    protected override double Effect()
    {
        return (double)QuantitySimCard * base.Effect();
    }
}