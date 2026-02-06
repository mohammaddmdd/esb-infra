namespace Mediator.Dgt.PodNotinou.InquiryEventActions.Models.ResponseModels
{
    public class ResultSmsMetadata
    {
        public bool? SendToChat { get; set; }

        public bool? ApplyDistribution { get; set; }

        public static ResultSmsMetadata Create(ResponseSmsMetadata data)
        {
            if (data == null)
                return null;

            return new ResultSmsMetadata()
            {
                SendToChat = data.SendToChat,
                ApplyDistribution = data.ApplyDistribution
            };
        }
    }
}
