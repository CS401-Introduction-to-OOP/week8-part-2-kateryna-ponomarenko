namespace Week8;

public static class BoxingTester
{
    public static void Test()
    {
        int a = 10;
//1
        object box = a;// copy object a in heap
//2
        int unbox = (int)box;// take it back and copy in stack(int)
//3
        Console.WriteLine($"original - {a}");
        Console.WriteLine($"unBoxed - {unbox}");
//4
        
    }
}