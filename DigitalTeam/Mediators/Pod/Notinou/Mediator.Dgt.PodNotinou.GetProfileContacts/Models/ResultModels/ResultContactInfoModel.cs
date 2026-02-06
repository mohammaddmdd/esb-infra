using Mediator.Dgt.PodNotinou.GetProfileContacts.Helper;
using Mediator.Dgt.PodNotinou.GetProfileContacts.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetProfileContacts.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodNotinou.GetProfileContacts.Models.ResultModels
{
    internal class ResultContactInfo
    {
        public long? Id { get; set; }

        public string InsertTime { get; set; }

        public string UpdateTime { get; set; }

        public string Email { get; set; }

        public string Mobile { get; set; }

        public long? SsoId { get; set; }

        public bool? Inherited { get; set; }

        public string OriginLevel { get; set; }

        internal static ResultContactInfo Create(ResponseContactInfo data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultContactInfo()
            {
                Id = data.Id,

                Email = data.Email,

                Mobile = data.Mobile,

                SsoId = data.SsoId,

                OriginLevel = data.OriginLevel,

                Inherited = data.Inherited,

                InsertTime = data.InsertTimestamp.ConvertMilliSecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),

                UpdateTime = data.UpdateTimestamp.ConvertMilliSecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger)
            };
        }
    }
}
