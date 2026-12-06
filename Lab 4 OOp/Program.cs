using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_4_OOp
{
    internal class Program
    {
        static void testAPlusBSquare<T>(T a, T b) where T : IMyNumber<T>
        {
            Console.WriteLine("=== Starting testing (a+b)^2=a^2+2ab+b^2 with a = " + a + ", b = " + b + " ===");
            T aPlusB = a.Add(b);
            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);
            Console.WriteLine("(a + b) = " + aPlusB);
            Console.WriteLine("(a+b)^2 = " + aPlusB.Multiply(aPlusB));
            Console.WriteLine(" = = = ");
            T curr = a.Multiply(a);
            Console.WriteLine("a^2 = " + curr);
            T wholeRightPart = curr;
            curr = a.Multiply(b); // ab
            curr = curr.Add(curr); // ab + ab = 2ab
            Console.WriteLine("2*a*b = " + curr);
            wholeRightPart = wholeRightPart.Add(curr);
            curr = b.Multiply(b);
            Console.WriteLine("b^2 = " + curr);
            wholeRightPart = wholeRightPart.Add(curr);
            Console.WriteLine("a^2+2ab+b^2 = " + wholeRightPart);
            Console.WriteLine("=== Finishing testing (a+b)^2=a^2+2ab+b^2 with a = " + a + ", b = " + b + " ===\n");
        }

        static void testSquaresDifference<T>(T a, T b) where T : IMyNumber<T>
        {
            Console.WriteLine("=== Starting testing (a-b) = (a^2-b^2)/(a+b) with a = " + a + ", b = " + b + " ===");
            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);

            T aMinusB = a.Subtract(b);
            Console.WriteLine("(a - b) = " + aMinusB);

            T aSquare = a.Multiply(a);
            T bSquare = b.Multiply(b);
            T numerator = aSquare.Subtract(bSquare); // a^2 - b^2
            T denominator = a.Add(b);                // a + b

            Console.WriteLine("(a^2 - b^2) = " + numerator);
            Console.WriteLine("(a + b) = " + denominator);

            // Ділення загорнуте в try-catch, щоб перевірити виняток DivideByZeroException, коли a + b = 0
            try
            {
                T rightPart = numerator.Divide(denominator);
                Console.WriteLine("(a^2 - b^2) / (a + b) = " + rightPart);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Caught expected exception: " + ex.Message);
            }

            Console.WriteLine("=== Finishing testing (a-b) = (a^2-b^2)/(a+b) with a = " + a + ", b = " + b + " ===\n");
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // Створюємо дві точки (через градуси для наочності)
            var p1 = PolarCoordinates.FromDegrees(4, 30);  // r = 4, кут 30°
            var p2 = PolarCoordinates.FromDegrees(2, 60);  // r = 2, кут 60°

            Console.WriteLine($"P1: {p1}");
            Console.WriteLine($"P2: {p2}\n");

            Console.WriteLine($"Додавання:  {p1.Add(p2)}");
            Console.WriteLine($"Віднімання: {p1.Subtract(p2)}");
            Console.WriteLine($"Множення:   {p1.Multiply(p2)}"); // Очікуємо r = 8, кут 90°
            Console.WriteLine($"Ділення:    {p1.Divide(p2)}");   // Очікуємо r = 2, кут -30° (330°)
            // 1. Обов'язкова перевірка (a+b)^2 з умови
            testAPlusBSquare(new MyFrac(1, 3), new MyFrac(1, 6));
            testAPlusBSquare(new MyComplex(1, 3), new MyComplex(1, 6));

            // 2. Перевірка віднімання та ділення через (a^2 - b^2) / (a + b)
            testSquaresDifference(new MyFrac(1, 3), new MyFrac(1, 6));
            testSquaresDifference(new MyComplex(1, 3), new MyComplex(1, 6));

            // 3. Перевірка винятку ділення на нуль (коли a + b = 0)
            testSquaresDifference(new MyFrac(1, 3), new MyFrac(-1, 3));
            testSquaresDifference(new MyComplex(2, 5), new MyComplex(-2, -5));

            // 4. Демонстрація роботи IComparable<MyFrac> (сортування)
            Console.WriteLine("=== Testing IComparable<MyFrac> sorting ===");
            MyFrac[] fracs = new MyFrac[]
            {
                new MyFrac(3, 4),
                new MyFrac(-1, 2),
                new MyFrac(2, 3),
                new MyFrac(1, 6),
                new MyFrac(4, 8) // Після скорочення стане 1/2
            };

            Console.WriteLine("Before sorting: " + string.Join(", ", (object[])fracs));
            Array.Sort(fracs);
            Console.WriteLine("After sorting:  " + string.Join(", ", (object[])fracs));

            Console.ReadKey();
        }
    }
}