using Mediator.In.Cms.GetIssuedStatements.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Cms.GetIssuedStatements.Models
{
    internal class ResultData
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