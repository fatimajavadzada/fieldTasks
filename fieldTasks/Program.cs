namespace fieldTasks;

internal class Program
{
    static void Main(string[] args)
    {
        Sum(10, 20);
        FindArea(10);
        SayHello("Fatima");
        Compare(5, 10);
        Check(7);
        int[] array = { 1, 2, 3, 4, 5 };
        SumArray(array);
        CheckOddorEven(10);
        FindYear(20);
        CheckAge(20);

        string password = Console.ReadLine();
        CheckPassword(password);

    }

    //Task1
    public static void Sum(int num1, int num2)
    {
        int sum = num1 + num2;
        Console.WriteLine(sum);
    }

    //Task2
    public static void FindArea(int num)
    {
        int area = num * num;
        Console.WriteLine(area);
    }

    //Task3
    public static void SayHello(string name)
    {
        Console.WriteLine("Salam " + name);
    }

    //Task4
    public static void Compare(int num1, int num2)
    {

        int max = (num1 > num2) ? num1 : num2;
        Console.WriteLine(max);
    }

    //Task5
    public static void Check(int num)
    {
        string result = (num > 0) ? "Musbetdir" : (num == 0) ? "Sifirdir" : "Menfidir";
        Console.WriteLine(result);
    }

    //Task6
    public static void SumArray(int[] array)
    {
        int sum = array.Sum();
        Console.WriteLine(sum);
    }

    //Task7
    public static void CheckOddorEven(int num)
    {
        if (num % 2 == 0)
        {
            Console.WriteLine("Cut ededdir");
        }
        else
        {
            Console.WriteLine("Tek ededdir");
        }
    }

    //Task8
    public static void FindYear(int num)
    {
        Console.WriteLine(DateTime.Now.Year - num);
    }

    //Task9
    public static void CheckAge(int num)
    {
        string result = num >= 16 ? "Suruculuk vesiqesi ala bilersen" : "Suruculuk vesiqesi ala bilmersen";
        Console.WriteLine(result);
    }

    //Task10
    public static void CheckPassword(string password)
    {
        if (password == "")
        {
            Console.WriteLine("Deyer daxil etmemisiniz");
        }
        else
        {
            if (password.Length <= 8)
            {
                Console.WriteLine("Password uzun olmalidir");
            }
            else
            {
                Console.WriteLine("Password duzgundur");
            }
        }
    }




}

