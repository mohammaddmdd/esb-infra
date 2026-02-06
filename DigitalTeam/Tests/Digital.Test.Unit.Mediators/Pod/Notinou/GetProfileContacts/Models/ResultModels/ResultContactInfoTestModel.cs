using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts.Models.ResponseModels;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts.Shared;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts.Models.ResultModels
{
    public class ResultContactInfoTest
    {
        public long? Id { get; set; }

        public string InsertTime { get; set; }

        public string UpdateTime { get; set; }

        public string Email { get; set; }

        public string Mobile { get; set; }

        public long? SsoId { get; set; }

        public bool? Inherited { get; set; }

        public string OriginLevel { get; set; }

        internal static ResultContactInfoTest Create(ResponseContactInfoTest data)
        {
            if (data == null)
                return null;

            return new ResultContactInfoTest()
            {
                Id = data.Id,

                Email = data.Email,

                Mobile = data.Mobile,

                SsoId = data.SsoId,

                OriginLevel = data.OriginLevel,

                Inherited = data.Inherited,

                InsertTime = data.InsertTimestamp.ToSafeStringDateTimeWithoutDefault(ConstVariables.ResultDateTimeFormat),

                UpdateTime = data.UpdateTimestamp.ToSafeStringDateTimeWithoutDefault(ConstVariables.ResultDateTimeFormat)
            };
        }
    }
}
