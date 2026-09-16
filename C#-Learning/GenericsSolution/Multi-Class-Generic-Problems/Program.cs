//"==========QUESTION:1=========="
    public class Box<T>
{
    public T Value { get; set; }

    public Box(T value)
    {
        this.Value = value;

    }
}
//"==========QUESTION:2=========="
public class Info<First, second>
{
    public First studentName { get; set; }
    public second studentAge { get; set; }

    public First productName { get; set; }
    public second productPrice { get; set; }

    public First employeeName { get; set; }
    public second employeeAge { get; set; }

    public Info(First studentName, second studentAge, First productName, second productPrice, First employeeName, second employeeAge)
    {
        this.studentName = studentName;
        this.studentAge = studentAge;
        this.productName = productName;
        this.productPrice = productPrice;
        this.employeeName = employeeName;
        this.employeeAge = employeeAge;
    }
    public override string ToString()
    {
        return $"Student Name: {studentName},\nStudent Age: {studentAge},\n Product Name: {productName},\n Product Price: {productPrice},\n Employee Name: {employeeName},\n Employee Age: {employeeAge}";
    }
}
//"==========QUESTION:3=========="
class student<TName, TAge>
{
    public TName Name { get; set; }
    public TAge Age { get; set; }

    public student(TName name, TAge age)
    {
        this.Name = name;
        this.Age = age;
    }

    public override string ToString()
    {
        return $"Name: {Name},\nAge: {Age}";
    }
}
class CourseInfo<TCourseName, TCredits>
{
    public TCourseName Name { get; set; }
    public TCredits Credits { get; set; }

    public CourseInfo(TCourseName name, TCredits credits)
    {
        this.Name = name;
        this.Credits = credits;
    }

    public override string ToString()
    {
        return $"Course Name: {Name},\nCredits: {Credits}";
    }
}
//"==========QUESTION:4=========="
class Product<TName, TPrice>
{
    public TName Name { get; set; }
    public TPrice Price { get; set; }
    public Product(TName name, TPrice price)
    {
        this.Name = name;
        this.Price = price;
    }
    public override string ToString()
    {
        return $"Product Name: {Name},\nPrice: {Price}";
    }
}
class Employee<TName, TSalary>
{
    public TName Name { get; set; }
    public TSalary Salary { get; set; }
    public Employee(TName name, TSalary salary)
    {
        this.Name = name;
        this.Salary = salary;
    }
    public override string ToString()
    {
        return $"Employee Name: {Name},\nSalary: {Salary}";
    }
}
//"==========PROGRAM CLASS=========="
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("==========QUESTION:1==========");
        Box<int> numbers = new Box<int>(50);
        Box<string> names = new Box<string>("Hanzala");

        Console.WriteLine(numbers.Value);
        Console.WriteLine(names.Value);

        Console.WriteLine("\n==========QUESTION:2==========");
        Info<string, int> info = new Info<string, int>("Hanzala", 20, "Laptop", 50000, "Ali", 30);
        Console.WriteLine(info);

        Console.WriteLine("\n==========QUESTION:3==========");
        student<string, int> student1 = new student<string, int>("Hanzala", 20);
        Console.WriteLine(student1);

        CourseInfo<string, int> course = new CourseInfo<string, int>("C#", 3);
        Console.WriteLine(course);

        Console.WriteLine("\n==========QUESTION:4==========");
        Product<string, int> product = new Product<string, int>("Laptop", 50000);
        Console.WriteLine(product);

        Employee<string, int> employee = new Employee<string, int>("Ali", 30000);
        Console.WriteLine(employee);
    }


}



