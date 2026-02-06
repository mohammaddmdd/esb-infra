using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Sitaad.Tax.InquiryBankTransactions.Models.SubModels
{
    public class InquiryData
    {
        public long? Id { get; set; }

        public string CreatedDate { get; set; }

        public string UpdatedDate { get; set; }

        public string State { get; set; }

        public List<ResultMessage> Message { get; set; }

        public static InquiryData Create(Response response)
        {
            if (response is null)
                return null;

            return new InquiryData
            {
                Id = response.Id,
                CreatedDate = response.CreatedDate,
                UpdatedDate = response.UpdatedDate,
                State = response.State,
                Message = response.Message != null && response.Message.Any() ? response.Message.Select(ResultMessage.Set).ToList() : null,
            };
        }
    }
}


