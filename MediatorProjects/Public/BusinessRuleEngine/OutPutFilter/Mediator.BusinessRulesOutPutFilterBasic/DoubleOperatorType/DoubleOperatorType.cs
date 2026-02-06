
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;
using System.Collections.Generic;

namespace Mediator.BusinessRulesOutPutFilterBasic
{
    internal class DoubleOperatorType : IDoCheck
    {
        DoCheckFactory doCheckFactory;
        public DoubleOperatorType(List<string> operators)
        {
            doCheckFactory = new DoCheckFactory();
            foreach (var item in operators)
            {
                switch (item)
                {
                    case CheckMethods.EqualName:
                        {
                            doCheckFactory.Register("double_single_equal", () => new Double_Single_Equal());
                            break;
                        }
                    case CheckMethods.NotEqualName:
                        {
                            doCheckFactory.Register("double_single_notequal", () => new Double_Single_NotEqual());
                            break;
                        }
                    case CheckMethods.LessThanName:
                        {
                            doCheckFactory.Register("double_single_lessthan", () => new Double_Single_LessThan());
                            break;
                        }
                    case CheckMethods.LessThanOrEqualName:
                        {
                            doCheckFactory.Register("double_single_lessthanorequal", () => new Double_Single_LessThanOrEqual());
                            break;
                        }
                    case CheckMethods.GreaterThanName:
                        {
                            doCheckFactory.Register("double_single_greaterthan", () => new Double_Single_GreaterThan());
                            break;
                        }
                    case CheckMethods.GreaterThanOrEqualName:
                        {
                            doCheckFactory.Register("double_single_greaterthanorequal", () => new Double_Single_GreaterThanOrEqual());
                            break;
                        }
                    case CheckMethods.BetweenName:
                        {
                            doCheckFactory.Register("double_double_between", () => new Double_Double_Between());
                            break;
                        }
                    case CheckMethods.InName:
                        {
                            doCheckFactory.Register("double_list_in", () => new Double_List_In());
                            break;
                        }
                    case CheckMethods.NotInName:
                        {
                            doCheckFactory.Register("double_list_notin", () => new Double_List_NotIn());
                            break;
                        }
                }
            }
        }

        void IDoCheck.DoCheck(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> erroritem)
        {
            doCheckFactory[CheckMethods.DoubleName+  "_"+ item.OperatorInputType.ToString().ToLower() + "_" + item.OperatorName.ToLower()]?.DoCheck(item, erroritem);
        }

    }
}