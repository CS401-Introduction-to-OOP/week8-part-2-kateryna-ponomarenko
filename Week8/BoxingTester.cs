namespace Week8;

public static class BoxingTester
{
    public static void Test()
    {
        int a = 10;
//1
        object obj = a;
//2
        int unbox = 0;
//3
        Console.WriteLine($"original - {a}");
        Console.WriteLine($"unBoxed - {unbox}");
//4
        
    }
}