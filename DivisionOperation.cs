using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RubConsole
{
    public class DivisionOperation : OperationBase
    {
        // Деление
        public override string Symbol => "/";
        public override string Name => "Деление";

        public override double Calculate(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Деление на ноль невозможно");  // Вызов исключения деления
            }
            
            return a / b;
        }
    }
}
