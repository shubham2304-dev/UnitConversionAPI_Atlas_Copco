using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UnitConversionAPI.DTOs;
using UnitConversionAPI.Interfaces;

namespace UnitConversionAPI.Controllers
{
    [ApiController]
    [Route("api/conversions")]
    public class ConversionsController : ControllerBase
    {
        private readonly IUnitConversionService _service;

        public ConversionsController(  IUnitConversionService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Convert( ConversionRequest request)
        {
            var result =   _service.Convert(request);

            return Ok(result);
        }
    }
}
