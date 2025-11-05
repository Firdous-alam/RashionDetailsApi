using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ApiGateway.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IpCheckerController : ControllerBase
    {
        [HttpGet]
        public string Get()
        {
            return "Firdous";
        }

        [HttpPost]
        public string Post()
        {
            return "Firdous";

        }

    }
}
