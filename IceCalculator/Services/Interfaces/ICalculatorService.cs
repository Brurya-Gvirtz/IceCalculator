using IceCalculator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IceCalculator.Services.Interfaces
{
    public interface ICalculatorService
    {
        double Calculate(CalculationRequest request);
        List<double> CalculateBatch(List<CalculationRequest> requests);
    }
}
