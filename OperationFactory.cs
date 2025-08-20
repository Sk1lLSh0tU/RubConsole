using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RubConsole
{
    public static class OperationFactory
    {
        private static readonly Dictionary<string, IOperation> _operations;

        static OperationFactory()
        {
            _operations = new Dictionary<string, IOperation>();

            // Регистрация стандартных операций
            RegisterOperation(new AdditionOperation());
            RegisterOperation(new SubtractionOperation());
        }


        public static void RegisterOperation(IOperation operation)
        {
            // Проверка на пристутствие операции
            if (operation == null)
            {
                throw new ArgumentNullException(nameof(operation));
            }

            _operations[operation.Symbol] = operation;

        }

        public static IOperation GetOperation(string symbol)
        {
            if (_operations.TryGetValue(symbol, out var operation))
            {
                return operation;
            }

            throw new KeyNotFoundException($"Операция '{symbol}' не найдена");
        }

        public static IEnumerable<IOperation> GetAllOperations()
        {
            return _operations.Values;
        }

        public static bool OperationExists(string symbol)
        {
            return _operations.ContainsKey(symbol);
        }


    }
}
