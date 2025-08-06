using IceCalculator.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IceCalculator.Services.Operations
{
    public class SubOperation : IOperation
    {
        public string Name => "sub";

        public double Execute(double a, double b)
        {
            return a - b;
        }
    }
}
