using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.FavaCar.GetUserRejecttionAdvocacyList.Models.SubModels
{
    public class ResultData
    {
        public List<UserRejectionAdvocacyResult> UserRejectionAdvocacies { get; set; }

        public static ResultData Create(Response response)
        {
            if (response?.Result is null || !response.Result.Any()) 
                return null;

            return new ResultData
            {
                UserRejectionAdvocacies = response.Result.Select(UserRejectionAdvocacyResult.Create).ToList()
            };
        }
    }
}
