using Test.Unit.Mediators.Cms.CreditCard.GetIssuedStatements.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cms.CreditCard.GetIssuedStatements.Builders.ResultModelBuilder
{
    public class ResultIssuedStatement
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