using Mediator.In.Bi.GetPersonnelInfo.Input.Models.UsersIdentityModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.In.Bi.GetPersonnelInfo.Input.Models.GetPersonnelInfoWithSsoIdModels
{
    public class GetPersonnelInfoWithSsoIdResult
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static GetPersonnelInfoWithSsoIdResult Create(UsersIdentityResult usersIdentityResult)
        {
            if (usersIdentityResult == null)
                return null;

            return new GetPersonnelInfoWithSsoIdResult
            {
                RsCode = usersIdentityResult.RsCode,
                Message = usersIdentityResult.Message,
                IsSuccess = usersIdentityResult.IsSuccess
            };
        }
    }
}