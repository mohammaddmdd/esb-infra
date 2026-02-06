using Mediator.Dgt.PodNotinou.GetProfiles.Helpers;
using Mediator.Dgt.PodNotinou.GetProfiles.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetProfiles.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodNotinou.GetProfiles.Models.ResultModels
{
    internal class ResultRole
    {
        public long? Id { get; set; }

        public string DisplayName { get; set; }

        public string Name { get; set; }

        public string InsertTime { get; set; }

        public string UpdateTime { get; set; }
        
        public long? OwnerSsoId { get; set; }

        public static ResultRole Create(ResponseRole data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultRole()
            {
                Id = data.Id,
                DisplayName = data.DisplayName,
                Name = data.Name,
                OwnerSsoId = data.OwnerSsoId,
                InsertTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
            };
        }
    }
}
