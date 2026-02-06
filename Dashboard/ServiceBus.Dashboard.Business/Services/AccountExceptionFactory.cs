using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using ServiceBus.Dashboard.Business.Resources;
using ServiceBus.Dashboard.Core.Business.Entities;
using ServiceBus.Dashboard.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.Exceptions;

namespace ServiceBus.Dashboard.Business.Services
{
    public class AccountExceptionFactory : IAccountExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public AccountExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public ServerException ChangeAccountRoleFailed(IEnumerable<IdentityError> errors)
        {
            return new ServerException("ChangeAccountRoleFailed",
                string.Join(",", errors.Select(e => e.Description).ToList()),
                errors);
        }

        public ServerException CreateAccountFailed(IEnumerable<IdentityError> errors)
        {
            return new ServerException("CreateAccountFailed",
                string.Join(",", errors.Select(e => e.Description).ToList()),
                errors);
        }

        public ServerException DeleteUserFailed(IEnumerable<IdentityError> errors)
        {
            return new ServerException("DeleteUserFailed",
                string.Join(",", errors.Select(e => e.Description).ToList()),
                errors);
        }

        public UnAuthorizedException LoginFailed()
        {
            return new UnAuthorizedException("LoginFailed", _stringLocalizer["LoginFailed"], false);
        }

        public ServerException ResetPasswordFailed(IEnumerable<IdentityError> errors)
        {
            return new ServerException("ResetPasswordFailed",
                string.Join(",", errors.Select(e => e.Description).ToList()),
                errors);
        }

        public EntityNotFoundException RoleNotFound(string role)
        {
            return new EntityNotFoundException(_stringLocalizer["RoleNotFound", role], typeof(Role), role);
        }

        public ServerException UpdateUserFailed(IEnumerable<IdentityError> errors)
        {
            return new ServerException("UpdateUserFailed",
                string.Join(",", errors.Select(e => e.Description).ToList()),
                errors);
        }

        public EntityNotFoundException UserNotFound(string userId)
        {
            return new EntityNotFoundException(_stringLocalizer["UserIdNotFound", userId], typeof(User), userId);
        }
    }
}