using Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Helpers;
using Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Models.ResultModels
{
    internal class ResultContactInfo
    {
        public string Email { get; set; }

        public long? Id { get; set; }

        public bool? Inherited { get; set; }

        public string InsertTime { get; set; }

        public string Mobile { get; set; }

        public string OriginLevel { get; set; }

        public long? SsoId { get; set; }

        public string UpdateTime { get; set; }

        public static ResultContactInfo Create(ResponseContactInfo data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultContactInfo()
            {
                Email = data.Email,
                Id = data.Id,
                Inherited = data.Inherited,
                Mobile = data.Mobile,
                OriginLevel = data.OriginLevel,
                SsoId = data.SsoId,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger)
            };
        }
    }
}