using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RubConsole
{

    // Вычитание
    public class SubtractionOperation : OperationBase
    {
        public override string Symbol => "-";
        public override string Name => "Вычитание";

        public override double Calculate(double a, double b)
        {
            return a - b;
        }
    }
}
