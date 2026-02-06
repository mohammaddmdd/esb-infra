using Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResultModels
{
    public class ResultCreationProcess
    {
        public long? Row { get; set; }

        public long? CardAccountCreationProcessType { get; set; }

        public long? Priority { get; set; }

        public bool? Mandatory { get; set; }

        public long? NextCreationProcessType { get; set; }

        public static ResultCreationProcess Create(ResponseCreationProcess data)
        {
            if (data is null)
                return null;

            return new ResultCreationProcess()
            {
                Row = data.Row,
                CardAccountCreationProcessType = data.CardAccountCreationProcessType,
                Priority = data.Priority,
                Mandatory = data.Mandatory,
                NextCreationProcessType = data.NextCreationProcessType
            };
        }
    }
}
