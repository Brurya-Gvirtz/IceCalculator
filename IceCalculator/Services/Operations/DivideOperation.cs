using IceCalculator.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IceCalculator.Services.Operations
{
    public class DivideOperation : IOperation
    {
        public string Name => "divide";

        public double Execute(double a, double b)
        {
            if (b == 0)
                throw new DivideByZeroException("Cannot divide by zero :(");

            return a / b;
        }
    }
}
