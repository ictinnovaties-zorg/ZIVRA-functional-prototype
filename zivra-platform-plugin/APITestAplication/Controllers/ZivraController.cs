using Microsoft.AspNetCore.Mvc;
using System;

namespace APITestAplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ZivraController : ControllerBase
    {
        [HttpGet]
        public IActionResult Index()
        {
            return Ok("Zivra API is working!");
        }

        [HttpPost]
        public IActionResult Post([FromBody] string value)
        {
            if (string.IsNullOrEmpty(value))
                return BadRequest("The input string cannot be null or empty.");


            var id = Guid.NewGuid();
            Console.WriteLine($"Ontvangen string: {value}, gegenereerd ID: {id}");

            return Ok(id);
        }
    }
}
