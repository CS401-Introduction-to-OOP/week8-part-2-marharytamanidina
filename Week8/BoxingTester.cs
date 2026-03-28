namespace Week8;

public static class BoxingTester
    {
        public static void Test()
        {
            int a = 10; //value
            object b = a; // value -> ref boxing
            int c = (int)b;// ref -> value unboxing
            Console.WriteLine($"a - {a},b - {b},c - {c}");
        }
    }
