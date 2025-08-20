using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RubConsole
{
    // Сложение
    public class AdditionOperation : OperationBase
    {
        public override string Symbol => "+";
        public override string Name => "Сложение";

        public override double Calculate(double a, double b)
        {
            return a + b;
        }
    }
    
}
