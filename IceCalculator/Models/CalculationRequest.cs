using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace IceCalculator.Models
{
    public class CalculationRequest
    {
        [Required]
        public string Operation { get; set; }
        [Required]
        public double FirstOperand { get; set; }
        [Required]
        public double SecondOperand { get; set; }
    }
}
