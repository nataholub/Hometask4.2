Console.WriteLine("Введіть перше число: ");
bool isSuccessful = int.TryParse(Console.ReadLine(), out int firstValue);
if (isSuccessful)
{
    Console.WriteLine("Введіть друге число: ");
    isSuccessful = int.TryParse(Console.ReadLine(), out int secondValue);
    if (isSuccessful)
    {
        Console.WriteLine("Введіть арифметичну дію (+, -, * або /): ");
        string action = Console.ReadLine();

        switch (action)
        {
            case "+":
                Console.WriteLine("Результат: " + (firstValue + secondValue));
                break;
            case "-":
                Console.WriteLine("Результат: " + (firstValue - secondValue));
                break;
            case "*":
                Console.WriteLine("Результат: " + (firstValue * secondValue));
                break;
            case "/":
                if (secondValue == 0)
                    Console.WriteLine("Ділити на 0 не можна");
                else
                    Console.WriteLine("Результат: " + ((double) firstValue / secondValue));
                break;
            default:
                Console.WriteLine("Невідома арифметична операція");
                break;
        }
    }
    else
        Console.WriteLine("Введено некоректне значення");
}
else
    Console.WriteLine("Введено некоректне значення");
