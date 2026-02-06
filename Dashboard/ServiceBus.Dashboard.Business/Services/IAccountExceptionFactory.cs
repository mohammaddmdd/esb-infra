using Microsoft.AspNetCore.Identity;
using ServiceBus.Dashboard.Core.Business.Exceptions;
using ServiceBus.Exceptions;
using System.Collections.Generic;

namespace ServiceBus.Dashboard.Business.Services
{
    public interface IAccountExceptionFactory
    {
        UnAuthorizedException LoginFailed();
        EntityNotFoundException RoleNotFound(string role);
        ServerException CreateAccountFailed(IEnumerable<IdentityError> errors);
        EntityNotFoundException UserNotFound(string userId);
        ServerException ChangeAccountRoleFailed(IEnumerable<IdentityError> errors);
        ServerException DeleteUserFailed(IEnumerable<IdentityError> errors);
        ServerException UpdateUserFailed(IEnumerable<IdentityError> errors);
        ServerException ResetPasswordFailed(IEnumerable<IdentityError> errors);
    }
}