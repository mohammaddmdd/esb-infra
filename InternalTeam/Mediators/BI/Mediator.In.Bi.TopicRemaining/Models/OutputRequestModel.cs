using System.Collections.Generic;

namespace Mediator.In.Bi.TopicRemaining.Models
{
    public class OutputRequestModel
    {
        public static Dictionary<string, string> Create(InputRequestModel inputRequestModel)
        {
            return new Dictionary<string, string>
            {
                {"TRANSACTION_DATE", inputRequestModel.TransactionDate.Replace("/", string.Empty)},
                {"TOPIC_CODE", inputRequestModel.TopicCode}
            };
        }
    }
}
