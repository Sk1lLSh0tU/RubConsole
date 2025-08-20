using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RubConsole
{

    // Умножение
    public class MultiplicationOperation : OperationBase
    {
        public override string Symbol => "*";
        public override string Name => "Умножение";


        public override double Calculate(double a, double b)
        {
            return a * b;
        }
        
    }
}
