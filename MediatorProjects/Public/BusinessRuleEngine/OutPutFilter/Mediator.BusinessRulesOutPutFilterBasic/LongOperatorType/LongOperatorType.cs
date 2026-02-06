
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.BusinessRulesOutPutFilterBasic
{
    internal class LongOperatorType : IDoCheck
    {
        DoCheckFactory doCheckFactory;
        public LongOperatorType(List<string> operators)
        {
            doCheckFactory = new DoCheckFactory();

            foreach (var item in operators)
            {
                switch (item)
                {
                    case CheckMethods.EqualName:
                        {
                            doCheckFactory.Register("long_single_equal", () => new Long_Single_Equal());
                            break;
                        }
                    case CheckMethods.NotEqualName:
                        {
                            doCheckFactory.Register("long_single_notequal", () => new Long_Single_NotEqual());
                            break;
                        }
                    case CheckMethods.LessThanName:
                        {
                            doCheckFactory.Register("long_single_lessthan", () => new Long_Single_LessThan());
                            break;
                        }
                    case CheckMethods.LessThanOrEqualName:
                        {
                            doCheckFactory.Register("long_single_lessthanorequal", () => new Long_Single_LessThanOrEqual());
                            break;
                        }
                    case CheckMethods.GreaterThanName:
                        {
                            doCheckFactory.Register("long_single_greaterthan", () => new Long_Single_GreaterThan());
                            break;
                        }
                    case CheckMethods.GreaterThanOrEqualName:
                        {
                            doCheckFactory.Register("long_single_greaterthanorequal", () => new Long_Single_GreaterThanOrEqual());
                            break;
                        }
                    case CheckMethods.BetweenName:
                        {
                            doCheckFactory.Register("long_double_between", () => new Long_Double_Between());
                            break;
                        }
                    case CheckMethods.InName:
                        {
                            doCheckFactory.Register("long_list_in", () => new Long_List_In());
                            break;
                        }
                    case CheckMethods.NotInName:
                        {
                            doCheckFactory.Register("long_list_notin", () => new Long_List_NotIn());
                            break;
                        }
                }
            }

        }

        public void DoCheck(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> errorItem)
        {
            doCheckFactory[CheckMethods.LongName+ "_" + item.OperatorInputType.ToString().ToLower() + "_" + item.OperatorName.ToLower()]?.DoCheck(item, errorItem);
        }
    }
}