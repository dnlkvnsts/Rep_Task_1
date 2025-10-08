class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("Введите первое число");
            string input1 = Console.ReadLine();

            double number1 = checkNumber(input1);



            Console.WriteLine("\nВведите второе число");
            string input2 = Console.ReadLine();

            double number2 = checkNumber(input2);

            while (true)
            {

                Console.WriteLine("\nВыберите арифметическую операцию");
                Console.WriteLine("1. + ");
                Console.WriteLine("2. - ");
                Console.WriteLine("3. * ");
                Console.WriteLine("4. / ");

                string operation = Console.ReadLine();


                switch (operation)
                {
                    case "+":
                        Console.WriteLine(number1 + number2);
                        break;
                    case "-":
                        Console.WriteLine(number1 - number2);
                        break;
                    case "*":
                        Console.WriteLine(number1 * number2);
                        break;
                    case "/":
                        while (true)
                        {
                            if (number2 == 0)
                            {
                                Console.WriteLine("На ноль делить нельзя.Введите корректное второе число");
                                number2 = double.Parse(Console.ReadLine());
                                Console.Write("\nРезультат:\n");
                            }
                            else
                            {
                                Console.WriteLine(number1 / number2);
                                break;
                            }
                        }
                        break;

                    default:
                        Console.WriteLine("Такой операции нет.Попробуйте ещё раз\n");
                        continue;
                }
                break;
            }


            Console.WriteLine("\nМеню");

            Console.WriteLine("1.Продолжить выполнение программы");
            Console.WriteLine("2.Завершить программу");

            string input3 = Console.ReadLine();

            int choice = checkChoice(input3);

            switch (choice)
            {
                case 1:
                    {
                        break;
                    }
                case 2:
                    {
                        return;
                    }
                default:
                    {
                        Console.WriteLine("Нет такого пункта.Попробуйте ещё раз :)");
                        break;
                    }
            }
        }
    }
    static double checkNumber(string input)
    {
        while (true)
        {
            if (!string.IsNullOrWhiteSpace(input) && double.TryParse(input, out double number))
            {
                double number1 = number;
                return number1;
            }

            Console.WriteLine("Введите корректное число");
            input = Console.ReadLine();
        }
    }

    static int checkChoice(string input)
    {
        while (true)
        {
            if (!string.IsNullOrWhiteSpace(input) && int.TryParse(input, out int choice) && (choice == 1 || choice == 2))
            {

                return choice;
            }

            Console.WriteLine("Нет такого пункта.Попробуйте ещё раз :)");
            input = Console.ReadLine();
        }
    }

}
