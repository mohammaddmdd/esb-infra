
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;
using System.Collections.Generic;

namespace Mediator.BusinessRulesOutPutFilterBasic
{
    internal class IntOperatorType : IDoCheck
    {
        DoCheckFactory doCheckFactory;
        public IntOperatorType(List<string> operators)
        {
            doCheckFactory = new DoCheckFactory();

            foreach (var item in operators)
            {
                switch (item)
                {
                    case CheckMethods.EqualName:
                        {
                            doCheckFactory.Register("int_single_equal", () => new Int_Single_Equal());
                            break;
                        }
                    case CheckMethods.NotEqualName:
                        {
                            doCheckFactory.Register("int_single_notequal", () => new Int_Single_NotEqual());
                            break;
                        }
                    case CheckMethods.LessThanName:
                        {
                            doCheckFactory.Register("int_single_lessthan", () => new Int_Single_LessThan());
                            break;
                        }
                    case CheckMethods.LessThanOrEqualName:
                        {
                            doCheckFactory.Register("int_single_lessthanorequal", () => new Int_Single_LessThanOrEqual());
                            break;
                        }
                    case CheckMethods.GreaterThanName:
                        {
                            doCheckFactory.Register("int_single_greaterthan", () => new Int_Single_GreaterThan());
                            break;
                        }
                    case CheckMethods.GreaterThanOrEqualName:
                        {
                            doCheckFactory.Register("int_single_greaterthanorequal", () => new Int_Single_GreaterThanOrEqual());
                            break;
                        }
                    case CheckMethods.BetweenName:
                        {
                            doCheckFactory.Register("int_double_between", () => new Int_Double_Between());
                            break;
                        }
                    case CheckMethods.InName:
                        {
                            doCheckFactory.Register("int_list_in", () => new Int_List_In());
                            break;
                        }
                    case CheckMethods.NotInName:
                        {
                            doCheckFactory.Register("int_list_notin", () => new Int_List_NotIn());
                            break;
                        }
                }
            }

        }

        void IDoCheck.DoCheck(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> erroritem)
        {
            doCheckFactory[CheckMethods.IntName+ "_" +item.OperatorInputType.ToString().ToLower() + "_" + item.OperatorName.ToLower()]?.DoCheck(item, erroritem);
        }

    }
}