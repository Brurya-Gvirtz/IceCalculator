using IceCalculator.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IceCalculator.Services.Operations
{
    public class AddOperation : IOperation
    {
        public string Name => "add";

        public double Execute(double a, double b)
        {
            return a + b;
        }
    }
}
