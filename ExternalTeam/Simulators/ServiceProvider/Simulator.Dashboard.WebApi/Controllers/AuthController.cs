using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Simulator.Shared.Models.ViewModels;
using System.Linq;
using System.Threading.Tasks;
using Simulator.Shared.Extensions;
using Simulator.Shared.Models;
using Simulator.Shared.Resources;
using Simulator.Shared.Interfaces;

namespace Simulator.Dashboard.WebApi.Controllers
{
    [Route("SimulatorApi/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserBusiness _userBusiness;
        private readonly ILogger _logger;

        public AuthController(IUserBusiness userBusiness, ILogger<ConditionController> logger)
        {
            _userBusiness = userBusiness;
            _logger = logger;
        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] Login login)
        {
            if (ModelState.IsValid)
            {
                if (login is null)
                    return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: MessageResource.LoginFailed));

                var validateUser = await _userBusiness.ValidateUser(login);
                if (validateUser == null)
                {
                    _logger.SimulatorEntityPersistence($"User:{login.UserName} failed to login");
                    return Unauthorized(await ApiResultFailed<bool>.Create(data: false, message: MessageResource.LoginFailed));
                }
                if (validateUser.IsSuccess)
                {
                    _logger.SimulatorEntityPersistence($"User:{login.UserName} successfully logined");
                    return Ok(await ApiResultSuccess<AuthenticatedResponse>.Create(data: validateUser));
                }
                else
                {
                    _logger.SimulatorEntityPersistence($"User:{login.UserName} failed to login");
                    return Unauthorized(await ApiResultFailed<bool>.Create(data: false, message: validateUser.Message, rsCode: validateUser.RsCode, failureType: validateUser.FailureType.Value));
                }
            }
            else
            {
                _logger.SimulatorEntityPersistence($"Login Failed({ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()})");
                return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
            }
        }
    }
}
