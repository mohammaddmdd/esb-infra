using System.Collections.Generic;
using System.Linq;
using Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetails.Builders.ResponseModelBuilders;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetails.Builders.ResultModelBuilders
{
    public class ResultData
    {
        public List<ResultSearchGroupPaya> SearchGroupPaya { get; set; }

        public static ResultData Create(Response data)
        {
            return new ResultData()
            {
                SearchGroupPaya = data.AchAsyncGroupCTServiceVO?.SearchAsyncGroupCTServiceVO?.Select(ResultSearchGroupPaya.Create).ToList()
            };
        }
    }
}