using Mediator.Dgt.Pod.CorePlatform.CreateDigitalDepositAccount.Helpers;
using Mediator.Dgt.Pod.CorePlatform.CreateDigitalDepositAccount.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.CreateDigitalDepositAccount.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.CreateDigitalDepositAccount.Models.ResultModels
{
    public class ResultDigitalAccount
    {
        public long? Id { get; set; }

        public string CreationDate { get; set; }

        public string Type { get; set; }

        public string Status { get; set; }

        public ResultUser User { get; set; }

        public static ResultDigitalAccount Create(ResponseDigitalAccount data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultDigitalAccount()
            {
                Id = data.Id,
                Status = data.Status,
                Type = data.Type,
                CreationDate = data.CreationDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                User = ResultUser.Create(data.User)
            };
        }
    }
}