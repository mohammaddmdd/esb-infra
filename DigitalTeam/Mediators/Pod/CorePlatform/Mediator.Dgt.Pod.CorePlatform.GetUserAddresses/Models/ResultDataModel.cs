using Mediator.Dgt.Pod.CorePlatform.GetUserAddresses.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.GetUserAddresses.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public List<ResultUserAddresses> Result { get; set; }



        internal static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;

            return new ResultData
            {
                Ott = response.Ott,
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Result = response.UserAddresses?.Select(userAddress => ResultUserAddresses.Create(userAddress)).ToList(),
            };
        }
    }
}
