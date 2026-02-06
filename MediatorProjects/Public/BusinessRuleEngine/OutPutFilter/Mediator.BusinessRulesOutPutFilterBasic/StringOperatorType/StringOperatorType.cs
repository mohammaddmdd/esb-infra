
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;
using System.Collections.Generic;

namespace Mediator.BusinessRulesOutPutFilterBasic
{
    internal class StringOperatorType : IDoCheck
    {
        DoCheckFactory doCheckFactory;
        public StringOperatorType(List<string> operators, string validAccounts)
        {
            doCheckFactory = new DoCheckFactory();

            foreach (var item in operators)
            {
                switch (item)
                {
                    case CheckMethods.EqualName:
                        {
                            doCheckFactory.Register("string_single_equal", () => new String_Single_Equal());
                            break;
                        }
                    case CheckMethods.NotEqualName:
                        {
                            doCheckFactory.Register("string_single_notequal", () => new String_Single_NotEqual());
                            break;
                        }
                    case CheckMethods.LessThanName:
                        {
                            doCheckFactory.Register("string_single_lessthan", () => new String_Single_LessThan());
                            break;
                        }
                    case CheckMethods.LessThanOrEqualName:
                        {
                            doCheckFactory.Register("string_single_lessthanorequal", () => new String_Single_LessThanOrEqual());
                            break;
                        }
                    case CheckMethods.GreaterThanName:
                        {
                            doCheckFactory.Register("string_single_greaterthan", () => new String_Single_GreaterThan());
                            break;
                        }
                    case CheckMethods.GreaterThanOrEqualName:
                        {
                            doCheckFactory.Register("string_single_greaterthanorequal", () => new String_Single_GreaterThanOrEqual());
                            break;
                        }
                    case CheckMethods.BetweenName:
                        {
                            doCheckFactory.Register("string_double_between", () => new String_Double_Between());
                            break;
                        }
                    case CheckMethods.InName:
                        {
                            doCheckFactory.Register("string_list_in", () => new String_List_In());
                            break;
                        }
                    case "amongvalidaccount":
                        {
                            doCheckFactory.Register("string_list_amongvalidaccount", () => new String_List_AmongValidAccount(validAccounts));
                            break;
                        }
                    case CheckMethods.NotInName:
                        {
                            doCheckFactory.Register("string_list_notin", () => new String_List_NotIn());
                            break;
                        }
                }

            }
        }

        void IDoCheck.DoCheck(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> erroritem)
        {
            doCheckFactory[CheckMethods.StringName + "_" + item.OperatorInputType.ToString().ToLower() + "_" + item.OperatorName.ToLower()]?.DoCheck(item, erroritem);
        }
    }
}
