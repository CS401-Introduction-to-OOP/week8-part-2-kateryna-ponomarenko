namespace Week8;

public static class BoxingTester
{
    public static void Test()
    {
        int a = 10;
//1
        object box = a;
//2
        int unbox = (int)box;
//3
        Console.WriteLine($"original - {a}");
        Console.WriteLine($"unBoxed - {unbox}");
//4
        
    }
}