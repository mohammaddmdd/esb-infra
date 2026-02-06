using System.Linq;
using System.Threading.Tasks;
using Simulator.Shared.Enums;
using Simulator.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Simulator.Shared.Extensions;
using Simulator.Shared.Interfaces;
using Simulator.Shared.Models.ViewModels;
using static Simulator.Shared.Models.ViewModels.UserModels;

namespace Simulator.Dashboard.WebApi.Controllers
{
    [Route("SimulatorApi/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IUserBusiness _userBusiness;


        public UserController(IUserBusiness userBusiness, ILogger<UserController> logger)
        {
            _userBusiness = userBusiness;
            _logger = logger;
        }
        [HttpGet("GetUsers")]
        public async Task<IActionResult> GetUsers()
        {
            _logger.SimulatorEntityPersistence("Fetch all users");
            return Ok(await _userBusiness.GetUsers(Request));
        }

        [HttpGet("GetUser")]
        public async Task<IActionResult> GetUser()
        {
            _logger.SimulatorEntityPersistence("Fetch all users");
            var user = await _userBusiness.GetUser(Request);
            return Ok(user);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser([FromRoute] long id)
        {
            var result = await _userBusiness.DeleteUser(id, Request);
            if (result.IsSuccess)
            {
                _logger.SimulatorEntityPersistence($"User with ID:{id} removed");
                return Ok(result);
            }
            else
            {
                var failedResult = result as ApiResultFailed<bool>;
                if (failedResult.FailureType == FailureType.BadRequest)
                {
                    _logger.SimulatorEntityPersistence($"User with ID:{id} can not be removed({failedResult.Message})");
                    return BadRequest(failedResult);
                }
                else
                {
                    _logger.SimulatorEntityPersistence($"User with ID:{id} not found");
                    return NotFound(failedResult);
                }
            }
        }

        [HttpPost]
        public async Task<IActionResult> InsertUpdateUser([FromBody] VmIndex user)
        {
            if (ModelState.IsValid)
            {
                var result = await _userBusiness.InsertUpdate(user, Request);
                if (result.IsSuccess)
                {
                    _logger.SimulatorEntityPersistence($"User:[{user.UserName}] Inserted");
                    return Ok(result);
                }
                else
                {
                    var failedResult = result as ApiResultFailed<bool>;
                    if (failedResult.FailureType == FailureType.BadRequest)
                    {
                        _logger.SimulatorEntityPersistence($"User:[{user.UserName}] could not be Inserted({failedResult.Message})");
                        return BadRequest(failedResult);
                    }
                    else
                    {
                        _logger.SimulatorEntityPersistence($"User:[{user.UserName}] could not be Inserted({failedResult.Message})");
                        return NotFound(failedResult);
                    }
                }
            }
            _logger.SimulatorEntityPersistence($"User:[{user.UserName}] could not be Inserted({ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()})");
            return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
        }

        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] UserPassword userPassword)
        {
            if (ModelState.IsValid)
            {
                var result = await _userBusiness.ChangePassword(userPassword, Request);
                if (result.IsSuccess)
                {
                    _logger.SimulatorEntityPersistence($"Password changed");
                    return Ok(result);
                }
                else
                {
                    var failedResult = result as ApiResultFailed<bool>;
                    if (failedResult.FailureType == FailureType.BadRequest)
                    {
                        _logger.SimulatorEntityPersistence($"Password could not be Inserted({failedResult.Message})");
                        return BadRequest(failedResult);
                    }
                    else
                    {
                        _logger.SimulatorEntityPersistence($"Password could not be Inserted({failedResult.Message})");
                        return NotFound(failedResult);
                    }
                }
            }
            _logger.SimulatorEntityPersistence($"Password could not be Inserted({ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()})");
            return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
        }
    }
}