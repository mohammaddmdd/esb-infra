
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;
using System.Collections.Generic;

namespace Mediator.BusinessRulesOutPutFilterBasic
{
    internal class FloatOperatorType : IDoCheck
    {
        DoCheckFactory doCheckFactory;
        public FloatOperatorType(List<string> operators)
        {
            doCheckFactory = new DoCheckFactory();

            foreach (var item in operators)
            {
                switch (item)
                {
                    case CheckMethods.EqualName:
                        {
                            doCheckFactory.Register("float_single_equal", () => new Float_Single_Equal());
                            break;
                        }
                    case CheckMethods.NotEqualName:
                        {
                            doCheckFactory.Register("float_single_notequal", () => new Float_Single_NotEqual());
                            break;
                        }
                    case CheckMethods.LessThanName:
                        {
                            doCheckFactory.Register("float_single_lessthan", () => new Float_Single_LessThan());
                            break;
                        }
                    case CheckMethods.LessThanOrEqualName:
                        {
                            doCheckFactory.Register("float_single_lessthanorequal", () => new Float_Single_LessThanOrEqual());
                            break;
                        }
                    case CheckMethods.GreaterThanName:
                        {
                            doCheckFactory.Register("float_single_greaterthan", () => new Float_Single_GreaterThan());
                            break;
                        }
                    case CheckMethods.GreaterThanOrEqualName:
                        {
                            doCheckFactory.Register("float_single_greaterthanorequal", () => new Float_Single_GreaterThanOrEqual());
                            break;
                        }
                    case CheckMethods.BetweenName:
                        {
                            doCheckFactory.Register("float_double_between", () => new Float_Double_Between());
                            break;
                        }
                    case CheckMethods.InName:
                        {
                            doCheckFactory.Register("float_list_in", () => new Float_List_In());
                            break;
                        }
                    case CheckMethods.NotInName:
                        {
                            doCheckFactory.Register("float_list_notin", () => new Float_List_NotIn());
                            break;
                        }
                }
            }

        }

        void IDoCheck.DoCheck(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> erroritem)
        {
            doCheckFactory[CheckMethods.FloatName+ "_" + item.OperatorInputType.ToString().ToLower() + "_" + item.OperatorName.ToLower()]?.DoCheck(item, erroritem);
        }

    }
}