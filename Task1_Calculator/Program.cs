using Task1_Calculator;

internal class Program
{
    private static void Main(string[] args)
    {
        Calculator calculator = new Calculator();

        Console.WriteLine("Введите первое число:"); 
        double number1 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Введите первое число:");
        double number2 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine($"Сложение: {calculator.Add(number1, number2)}");
        Console.WriteLine($"Вычитание: {calculator.Subtract(number1, number2)}");
        Console.WriteLine($"Умножение: {calculator.Multiply(number1, number2)}");
        Console.WriteLine($"Деление: {calculator.Divide(number1, number2)}");

        Console.ReadLine();
    }
}