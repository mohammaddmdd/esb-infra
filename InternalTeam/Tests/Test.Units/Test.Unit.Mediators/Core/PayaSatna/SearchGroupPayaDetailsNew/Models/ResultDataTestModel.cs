using System.Collections.Generic;
using System.Linq;
using Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetailsNew.Models.ResultModels;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetailsNew.Models
{
    public class ResultDataTest
    {
        public List<ResultSearchGroupPayaTest> SearchGroupPaya { get; set; }

        public static ResultDataTest Create(ResponseTest data)
        {
            if (data == null)
                return null;

            return new ResultDataTest()
            {
                SearchGroupPaya = data.AchAsyncGroupCTServiceVO?.SearchAsyncGroupCTServiceVO?.Select(ResultSearchGroupPayaTest.Create).ToList()
            };
        }
    }
}