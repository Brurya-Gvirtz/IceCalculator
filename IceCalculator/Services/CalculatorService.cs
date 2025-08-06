using IceCalculator.Models;
using IceCalculator.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IceCalculator.Services
{
    public class CalculatorService : ICalculatorService
    {
        private readonly Dictionary<string, IOperation> _operations;

        public CalculatorService(IEnumerable<IOperation> operations)
        {
            _operations = operations.ToDictionary(op => op.Name.ToLower());
        }

        public double Calculate(CalculationRequest request)
        {
            if (!_operations.TryGetValue(request.Operation.ToLower(), out var op))
                throw new InvalidOperationException("Unsupported operation :(");

            return op.Execute(request.FirstOperand, request.SecondOperand);
        }

        public List<double> CalculateBatch(List<CalculationRequest> requests)
        {
            return requests.Select(Calculate).ToList();
        }
    }
}
