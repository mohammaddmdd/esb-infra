using ibmmq_samples;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class IBMController : ControllerBase
    {
        [HttpPost]
        public IActionResult Put(Model model)
        {
            var result = new Rocket2().dosth(model.Count, model.QueueName, model.Message);
            return Ok(result);
        }
    }
}
