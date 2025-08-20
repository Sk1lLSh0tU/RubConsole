using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace RubConsole
{
    public class CalculatorApp
    {

        public void Run()
        {
            Console.WriteLine("Калькулятор");
            Console.WriteLine("============================");

            while (true)
            {
                try
                {
                    ProcessCalculation();

                    Console.WriteLine("\nНажмите 'q' для выхода");
                    if (Console.ReadLine() == "q") break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

            private void ProcessCalculation()
            {
                // Ввод переменных
                double a = ReadDouble("Введите переменную a: ");
                double b = ReadDouble("Введите переменную b: ");

                // Доступные операции
                ShowAvailableOperations();

                // Выбор операции
                string operationSymbol = ReadOperationSymbol();

                
                IOperation operation = OperationFactory.GetOperation(operationSymbol);
                double result = operation.Calculate(a, b);
                
                // Вывод результата
                Console.WriteLine($"\nРезультат: {a} {operation.Symbol} {b} = {result}");
            }

            private double ReadDouble(string userEnter)
            {
                while (true) 
                {
                    Console.Write(userEnter);
                    if (double.TryParse(Console.ReadLine(), out double result))
                    {
                        return result;
                    }

                    Console.WriteLine("Некорректный ввод. Пожалуйста, введите число.");
                }
            }

            private void ShowAvailableOperations()
            {
                Console.WriteLine("\nДоступные операции:");
                foreach (var operation in OperationFactory.GetAllOperations())
                {
                    Console.WriteLine($"{operation.Symbol} - {operation.Name}");
                }
            }

            private string ReadOperationSymbol()
            {
                while(true) 
                {
                    
                    Console.Write("\nВыберите операцию");
                    string input = Console.ReadLine();

                    if (!string.IsNullOrEmpty(input) && OperationFactory.OperationExists(input))
                    {
                        return input;
                    }

                    Console.WriteLine("Неизвестная операция. Пожалуйста, повторите выбор.");
                }
            }

    }
}
