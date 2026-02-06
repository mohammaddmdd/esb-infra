using Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models.OutputRequestModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models
{
    public class OutputRequest
    {
        public List<OutputUserProfileRequest> UserProfileRequest { get; set; }

        public static OutputRequest Create(InputRequest data, ILogger logger)
        {
            if (data == null)
                return null;

            return new OutputRequest
            {
                UserProfileRequest = data?.UserProfileRequest?.Select(x => OutputUserProfileRequest.Create(x, logger)).ToList()
            };
        }
    }
}