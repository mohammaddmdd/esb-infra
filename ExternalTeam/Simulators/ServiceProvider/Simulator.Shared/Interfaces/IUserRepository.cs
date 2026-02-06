using System.Threading.Tasks;
using Simulator.Shared.Models;
using System.Collections.Generic;
using Simulator.Shared.Models.EntityModels;
using Simulator.Shared.Enums;
using Microsoft.AspNetCore.Http;

namespace Simulator.Shared.Interfaces
{
    public interface IUserRepository
    {
        Task<DbResult<User>> GetUser(long id);
        Task<DbResult<IEnumerable<User>>> GetUsers(Role role, int areaId);
        Task<DbResult<bool>> DeleteUser(long id, Role userRole, int userAreaId);
        Task<DbResult<bool>> UpSert(User user, Role role, bool changePassword = false);
        Task<DbResult<User>> GetUser(string username, string hashPassword);
        Task<DbResult<User>> GetUser(string username);
    }
}