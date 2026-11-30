Person person = new Person("Tom");
Console.WriteLine(person.Name);
person.Print();
Employee employee = new Employee("Sam", "Sumsung", 25);
Console.WriteLine(employee.Company);
employee.Print();
//employee.age;
class Person
{
    private string _name = "";
    protected int Age;
    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }
    public Person(string _n)
    {
        Name = _n;
    }
    public void Print()
    {
        Console.WriteLine(Name);
    }
}
class Employee: Person
{
    public string Company { get; set; }
    public  Employee(string _n, string _c, int _a):base(_n)
        {
        Company = _c;
        Age = _a;
    }
    public double Salary()
    {
        return Age * 2000;
    }
}