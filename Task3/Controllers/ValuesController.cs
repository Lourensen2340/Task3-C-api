using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Numerics;

namespace Task3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LcmController : ControllerBase
    { 
        [HttpGet("v1/lcm")]
        public IActionResult GetLcm([FromQuery] string? x, [FromQuery] string? y)
        {
            if (!TryParseNatural(x, out BigInteger first) || !TryParseNatural(y, out BigInteger second))
            {
                return Content("NaN", "text/plain");
            }

            BigInteger gcd = BigInteger.GreatestCommonDivisor(first, second);
            BigInteger lcm = (first / gcd) * second;
            return Content(lcm.ToString(CultureInfo.InvariantCulture), "text/plain");
        }

        private bool TryParseNatural(string? raw, out BigInteger value)
        {
            value = BigInteger.Zero;
           
            if (string.IsNullOrWhiteSpace(raw))
            {
                return false;
            
            }
            
            return BigInteger.TryParse(
                raw.Trim(),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out value)
                && value > BigInteger.Zero;
        
        }
    }
}
