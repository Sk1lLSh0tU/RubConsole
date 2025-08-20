using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RubConsole
{
    public interface IOperation
    {
        string Symbol { get; }
        string Name { get; }
        double Calculate(double a, double b);
    }

    public abstract class OperationBase : IOperation
    {
        public abstract string Symbol { get; }
        public abstract string Name { get; }
        public abstract double Calculate(double a, double b);

        public override string ToString()
        { 
            return $"{Symbol} - {Name}";
        }
       
    }
}
