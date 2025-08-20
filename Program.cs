using RubConsole;

class Program
{
    static void Main(string[] args)
    {
        // Добавление новых операций (и примеры расширения)
        OperationFactory.RegisterOperation(new MultiplicationOperation());
        OperationFactory.RegisterOperation(new DivisionOperation());

        // Запуск приложения
        var app = new CalculatorApp();
        app.Run();
    }
}