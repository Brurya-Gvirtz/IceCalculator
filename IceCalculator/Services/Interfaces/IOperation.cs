using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IceCalculator.Services.Interfaces
{
    public interface IOperation
    {
        string Name { get; }
        double Execute(double a, double b);
    }
}
