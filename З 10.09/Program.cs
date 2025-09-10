using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//namespace З_10._09
//{
//    internal class Program
//    {
//        static void Main()
//        {
//            Console.Write("Введите первое число: ");
//            int a = int.Parse(Console.ReadLine());

//            Console.Write("Введите второе число: ");
//            int b = int.Parse(Console.ReadLine());

//            if (a == b)
//                Console.WriteLine("Числа равны.");
//            else
//                Console.WriteLine("Числа не равны.");
//        }
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введите первое число: ");
//        int a = int.Parse(Console.ReadLine());

//        Console.Write("Введите второе число: ");
//        int b = int.Parse(Console.ReadLine());

//        if (b == 0)
//        {
//            Console.WriteLine("Ошибка: на ноль делить нельзя!");
//        }
//        else if (a % b == 0)
//        {
//            Console.WriteLine($"{a} делится на {b} без остатка.");
//        }
//        else
//        {
//            Console.WriteLine($"{a} не делится на {b} без остатка.");
//        }
//    }
//}




//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введите число от 1 до 100: ");
//        int n = int.Parse(Console.ReadLine());

//        if (n >= 1 && n <= 100)
//        {
//            if (n > 50)
//                Console.WriteLine("Число больше 50.");
//            else if (n < 50)
//                Console.WriteLine("Число меньше 50.");
//            else
//                Console.WriteLine("Число равно 50.");
//        }
//        else
//        {
//            Console.WriteLine("Ошибка: число вне диапазона 1–100.");
//        }
//    }
//}



class Program
{
    static void Main()
    {
        Console.Write("Введите первое число: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Введите второе число: ");
        int b = int.Parse(Console.ReadLine());

        Console.WriteLine(
            (a > b) ? "Первое число больше второго"
          : (a < b) ? "Первое число меньше второго"
          : "Числа равны"
        );
    }
}
