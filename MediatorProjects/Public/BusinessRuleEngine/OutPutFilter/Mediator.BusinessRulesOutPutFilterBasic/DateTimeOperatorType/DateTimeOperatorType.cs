
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;
using System.Collections.Generic;

namespace Mediator.BusinessRulesOutPutFilterBasic
{
    internal class DateTimeOperatorType : IDoCheck
    {
        DoCheckFactory doCheckFactory;
        public DateTimeOperatorType(List<string> operators)
        {
            doCheckFactory = new DoCheckFactory();

            foreach (var item in operators)
            {
                switch (item)
                {
                    case CheckMethods.EqualName:
                        {
                            doCheckFactory.Register("datetime_single_equal", () => new DateTime_Single_Equal());
                            break;
                        }
                    case CheckMethods.NotEqualName:
                        {
                            doCheckFactory.Register("datetime_single_notequal", () => new DateTime_Single_NotEqual());
                            break;
                        }
                    case CheckMethods.LessThanName:
                        {
                            doCheckFactory.Register("datetime_single_lessthan", () => new DateTime_Single_LessThan());
                            break;
                        }
                    case CheckMethods.LessThanOrEqualName:
                        {
                            doCheckFactory.Register("datetime_single_lessthanorequal", () => new DateTime_Single_LessThanOrEqual());
                            break;
                        }
                    case CheckMethods.GreaterThanName:
                        {
                            doCheckFactory.Register("datetime_single_greaterthan", () => new DateTime_Single_GreaterThan());
                            break;
                        }
                    case CheckMethods.GreaterThanOrEqualName:
                        {
                            doCheckFactory.Register("datetime_single_greaterthanorequal", () => new DateTime_Single_GreaterThanOrEqual());
                            break;
                        }
                    case CheckMethods.BetweenName:
                        {
                            doCheckFactory.Register("datetime_double_between", () => new DateTime_Double_Between());
                            break;
                        }
                }
            }
        }

        public void DoCheck(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> errorItem)
        {
            doCheckFactory[CheckMethods.DateTimeName+ "_" + item.OperatorInputType.ToString().ToLower() + "_" + item.OperatorName.ToLower()]?.DoCheck(item, errorItem);
        }
    }
}