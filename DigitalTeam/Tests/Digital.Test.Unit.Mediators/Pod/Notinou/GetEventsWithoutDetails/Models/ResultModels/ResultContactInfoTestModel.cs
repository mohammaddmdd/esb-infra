using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Models.ResponseModels;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Shared;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Models.ResultModels
{
    public class ResultContactInfoTest
    {
        public string Email { get; set; }

        public long? Id { get; set; }

        public bool? Inherited { get; set; }

        public string InsertTime { get; set; }

        public string Mobile { get; set; }

        public string OriginLevel { get; set; }

        public long? SsoId { get; set; }

        public string UpdateTime { get; set; }

        public static ResultContactInfoTest Create(ResponseContactInfoTest data)
        {
            if (data == null)
                return null;

            return new ResultContactInfoTest()
            {
                Email = data.Email,
                Id = data.Id,
                Inherited = data.Inherited,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
                Mobile = data.Mobile,
                OriginLevel = data.OriginLevel,
                SsoId = data.SsoId,
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
            };
        }
    }
}
