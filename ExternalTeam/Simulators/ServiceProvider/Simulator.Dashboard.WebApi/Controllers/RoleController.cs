using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Simulator.Business;
using Simulator.DbLayer.EF.Infrastructure;
using Simulator.Shared.Enums;
using Simulator.Shared.Models;
using Simulator.Shared.Resources;
using Simulator.Shared.Extensions;
using Microsoft.AspNetCore.Identity;
using Simulator.Shared.Models.ViewModels;
using Simulator.Shared.Models.EntityModels;
using Microsoft.AspNetCore.Authorization;

namespace Simulator.Dashboard.WebApi.Controllers
{
    [Route("SimulatorApi/[controller]")]
    [Authorize()]
    public class RoleController : ControllerBase
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger _logger;


        public RoleController(SimulatorDbContext context, RoleManager<IdentityRole> roleManager, ILogger<RoleController> logger)
        {
            _roleManager = roleManager;
            _logger = logger;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRole([FromRoute] string id)
        {
            var existingRole = await _roleManager.FindByIdAsync(id);
            //_logger.SimulatorEntityPersistence($"Role with ID:{existingRole.Id} found");

            if (existingRole == null)
            {
                _logger.SimulatorEntityPersistence($"Role with ID:{id} not found");
                return NotFound(await ApiResultFailed<IdentityRole>.Create(string.Format(MessageResource.ModuleNotFound, id), failureType: FailureType.NotFound));
            }
            else
            {
                _logger.SimulatorEntityPersistence($"Role with ID:{id} found");
                return Ok(await ApiResultSuccess<IdentityRole>.Create(existingRole));
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetRoles()
        {
            return Ok(await _roleManager.Roles.ToListAsync());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole([FromRoute] string id)
        {
            var existingRole = await _roleManager.FindByIdAsync(id);

            if (existingRole == null)
                return NotFound(await ApiResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.RoleNotFound, id)));

            _logger.SimulatorEntityPersistence($"Role with ID:{existingRole?.Id} found");
            var result = await _roleManager.DeleteAsync(existingRole);

            if (result.Succeeded)
            {
                _logger.SimulatorEntityPersistence($"Role:[{existingRole?.Name}] Deleted");
                return Ok(await ApiResultSuccess<bool>.Create(true));
            }
            else
            {
                _logger.SimulatorEntityPersistence($"Role:[{existingRole?.Name}] could not be Deleted({result.Errors.Select(e => e.Description).FirstOrDefault()})");
                return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: result.Errors.Select(e => e.Description).FirstOrDefault()));
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpSertRole([FromBody] RoleModels.UpSert role)
        {
            if (ModelState.IsValid)
            {
                if (string.IsNullOrWhiteSpace(role.Id))
                {
                    var result = await _roleManager.CreateAsync(new IdentityRole()
                    {
                        Name = role.Name
                    });

                    if (result.Succeeded)
                    {
                        _logger.SimulatorEntityPersistence($"Role:[{role?.Name}] Inserted");
                        return Ok(await ApiResultSuccess<bool>.Create(true));
                    }
                    else
                    {
                        _logger.SimulatorEntityPersistence($"Role:[{role?.Name}] could not be Inserted({result.Errors.Select(e => e.Description).FirstOrDefault()})");
                        return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: result.Errors.Select(e => e.Description).FirstOrDefault()));
                    }
                }
                else
                {
                    var existingRole = await _roleManager.FindByIdAsync(role.Id);

                    if (existingRole == null)
                        return NotFound(await ApiResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.RoleNotFound, role.Id)));

                    _logger.SimulatorEntityPersistence($"Role with ID:{existingRole?.Id} found");
                    existingRole.Name = role.Name;

                    var result = await _roleManager.UpdateAsync(existingRole);

                    if (result.Succeeded)
                    {
                        _logger.SimulatorEntityPersistence($"Role:[{role?.Name}] Updated");
                        return Ok(await ApiResultSuccess<bool>.Create(true));
                    }
                    else
                    {
                        _logger.SimulatorEntityPersistence($"Role:[{role?.Name}] could not be Updated({result.Errors.Select(e => e.Description).FirstOrDefault()})");
                        return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: result.Errors.Select(e => e.Description).FirstOrDefault()));
                    }
                }

            }
            _logger.SimulatorEntityPersistence($"Role:[{role?.Name}] could not be {(string.IsNullOrWhiteSpace(role.Id) ? "Inserted" : "Updated")}({ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()})");
            return BadRequest(await ApiResultFailed<bool>.Create(data: false, message: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()));
        }
    }
}
