using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IceCalculator.Models;
using IceCalculator.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IceCalculator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CalculatorController : Controller
    {
        private readonly ICalculatorService _calculatorService;

        public CalculatorController(ICalculatorService calculatorService)
        {
            _calculatorService = calculatorService;
        }

        [HttpPost("calculate")]
        public IActionResult Calculate([FromBody] CalculationRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Invalid or missing input. Operands must be numbers.");
                }
                double reply = _calculatorService.Calculate(request);
                return Ok(new CalculationReply() { Result = reply });
            }
            catch (DivideByZeroException ex)
            {
                return BadRequest(ex.Message);
            }
            catch(InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("batch")]
        public IActionResult CalculateBatch([FromBody] BatchCalculationRequest batchRequest)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Invalid or missing input. Operands must be numbers.");
                }
                var results = _calculatorService.CalculateBatch(batchRequest.Calculations);
                return Ok(results);
            }
            catch (DivideByZeroException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
