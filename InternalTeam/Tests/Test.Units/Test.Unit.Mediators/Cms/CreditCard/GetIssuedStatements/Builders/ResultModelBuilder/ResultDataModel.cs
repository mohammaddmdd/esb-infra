using System.Collections.Generic;
using System.Linq;
using Test.Unit.Mediators.Cms.CreditCard.GetIssuedStatements.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cms.CreditCard.GetIssuedStatements.Builders.ResultModelBuilder
{
    public class ResultData
    {
        public List<ResultIssuedStatement> IssuedStatements { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                IssuedStatements = response.FileNumbers?.Select(ResultIssuedStatement.Create).ToList()
            };
        }
    }
}