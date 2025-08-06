using IceCalculator.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IceCalculator.Services.Operations
{
    public class MultiplyOperation : IOperation
    {
        public string Name => "multiply";

        public double Execute(double a, double b)
        {
            return a * b;
        }
    }
}
