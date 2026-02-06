using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Simulator.DbLayer.EF.Infrastructure;
using Simulator.Shared.Enums;
using Simulator.Shared.Extensions;
using Simulator.Shared.Models;
using Simulator.Shared.Models.EntityModels;
using Simulator.Shared.Models.ViewModels;
using Simulator.Shared.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Simulator.Shared.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Simulator.DbLayer.EF.Repository
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        private readonly SimulatorDbContext _context;
        private readonly ILogger _logger;

        public UserRepository(SimulatorDbContext context, ILogger<UserRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<DbResult<User>> GetUser(long id)
        {
            var existingUser = await _context.Users.AsNoTracking().SingleOrDefaultAsync(m => m.Id == id);

            if (existingUser == null)
                return await DbResultFailed<User>.Create(string.Format(MessageResource.UserNotFound, id), failureType: FailureType.NotFound);

            _logger.SimulatorEntityPersistence($"User with ID:{existingUser?.Id} found");
            return await DbResultSuccess<User>.Create(existingUser);
        }

        public async Task<DbResult<User>> GetUser(string username, string hashPassword)
        {
            var user = await _context.Users.Include(x => x.Area).Where(u => u.UserName == username && u.Password == hashPassword).AsNoTracking().FirstOrDefaultAsync();
            if (user == null)
                return await DbResultFailed<User>.Create(string.Format(MessageResource.UserNotFound, username), failureType: FailureType.NotFound);
            if (user.State == State.Inactive)
                return await DbResultFailed<User>.Create(string.Format(MessageResource.InactiveUser, username), failureType: FailureType.InactiveUser, rsCode: (int)FailureType.InactiveUser);
            return await DbResultSuccess<User>.Create(user);
        }

        public async Task<DbResult<User>> GetUser(string username)
        {
            var user = await _context.Users.Where(u => u.UserName == username).FirstOrDefaultAsync();
            if (user == null)
                return await DbResultFailed<User>.Create(string.Format(MessageResource.UserNotFound, username), failureType: FailureType.NotFound);
            return await DbResultSuccess<User>.Create(user);
        }

        public async Task<DbResult<IEnumerable<User>>> GetUsers(Role role, int areaId)
        {
            if (role == Role.User)
                return await DbResultFailed<IEnumerable<User>>.Create(string.Format(MessageResource.AccessDenied), failureType: FailureType.Forbidden);

            var users = role == Role.SuperAdmin
                ? await _context.Users.Include(x => x.Area).AsNoTracking().ToListAsync() :
                await _context.Users.Include(x => x.Area).Where(x => x.AreaId == areaId).AsNoTracking().ToListAsync();
            _logger.SimulatorEntityPersistence($"{users?.Count} Users found");
            return await DbResultSuccess<IEnumerable<User>>.Create(users);
        }

        public async Task<DbResult<bool>> DeleteUser(long id, Role userRole, int userAreaId)
        {
            try
            {
                var existingUser = await _context.Users.SingleOrDefaultAsync(m => m.Id == id);
                if (existingUser == null)
                {
                    return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.UserNotFound, id), failureType: FailureType.NotFound);
                }

                _logger.SimulatorEntityPersistence($"User with ID:{existingUser?.Id} found for deleting");
                if ((userRole == Role.Admin && existingUser.AreaId == userAreaId) || existingUser.Role == Role.SuperAdmin || userRole == Role.SuperAdmin)
                {
                    existingUser.State = State.Inactive;
                    _context.Entry(existingUser).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                    return await DbResultSuccess<bool>.Create(true);
                }
                else
                    return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.AccessDeniedToRemove, id), failureType: FailureType.Forbidden);

            }
            catch (Exception ex)
            {
                return TranslateException(ex);
            }
        }

        public async Task<DbResult<bool>> UpSert(User user, Role role, bool changePassword = false)
        {
            try
            {
                if (user.Id == 0)
                {
                    _context.Add(user);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    var existingUser = await _context.Users.FindAsync(user.Id);
                    if (role != Role.User)
                    {
                        existingUser.UserName = user.UserName;
                        existingUser.State = user.State;
                        existingUser.Role = user.Role;
                        existingUser.AreaId = user.AreaId;
                    }
                    existingUser.Password = changePassword ? user.Password : existingUser.Password;
                    existingUser.LastName = user.LastName;
                    existingUser.FirstName = user.FirstName;
                    existingUser.MobileNumber = user.MobileNumber;
                    existingUser.Description = user.Description;
                    _context.Entry(existingUser).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                }

                return await DbResultSuccess<bool>.Create(true);

            }
            catch (Exception ex)
            {
                return TranslateException(ex, user);
            }
        }

        protected override DbResultFailed<bool> GetErrorMessage(Exception ex, DbResultFailed<bool> result, User entity = null)
        {

            switch ((ex as SqlException).Number)
            {
                case 2601:
                    if (ex.Message.Contains("IX_User_UserName"))
                        result.Message = string.Format(MessageResource.ThisUsernameIsDuplicate, entity.UserName);
                    break;

                default:
                    result.Message = ex.Message;
                    break;
            }

            _logger.EntityPersistenceCatch(result.Message, ex);
            return result;
        }
    }
}