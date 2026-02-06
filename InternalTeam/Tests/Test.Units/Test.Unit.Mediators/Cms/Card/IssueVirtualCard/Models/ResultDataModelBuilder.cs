using Mediator.In.Cms.IssueVirtualCard.Models;
using System.Linq;

namespace Test.Unit.Mediators.Cms.Card.IssueVirtualCard.Models
{
    public class ResultDataModelBuilder
    {
        public static ResultDataModel CreateSuccessful(string CardPAN,string ExpireDate)
        {
            return new ResultDataModel
            {
                CardNumber = CardPAN,
                ExpireDate =ExpireDate
            };
        }
    }
}