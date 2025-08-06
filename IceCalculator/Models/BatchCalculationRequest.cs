using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IceCalculator.Models
{
    public class BatchCalculationRequest
    {
        public List<CalculationRequest> Calculations { get; set; }
    }
}
