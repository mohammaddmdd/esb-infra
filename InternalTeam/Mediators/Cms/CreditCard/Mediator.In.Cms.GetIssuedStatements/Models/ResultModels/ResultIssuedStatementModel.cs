using Mediator.In.Cms.GetIssuedStatements.Models.ResponseModels;

namespace Mediator.In.Cms.GetIssuedStatements.Models.ResultModels
{
    internal class ResultIssuedStatement
    {
        public string FileNumber { get; set; }

        public static ResultIssuedStatement Create(ResponseFileNumbers data)
        {
            if (data == null)
                return null;

            return new ResultIssuedStatement
            {
                FileNumber = data.FileNumber
            };
        }
    }
}