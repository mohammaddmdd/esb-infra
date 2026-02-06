
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;
using System;
using System.Collections.Generic;

namespace Mediator.BusinessRulesOutPutFilterBasic
{
    internal class DateTime_Single_Equal : IDoCheck
    {
        public void DoCheck(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> errorItem)
        {
            CheckMethods.DoCheckEqual(item, errorItem, CheckMethods.DateTimeName);

            //try
            //{
            //    if (!(item.Values.Count > 0) ||
            //        !(item.ExpectedValues.Count > 0))
            //        errorItem.Add(CheckMethods.JsonToSafeObject(item.SpecificError));
            //    else
            //    {
            //        var dt1 = DateTime.Parse(item.ExpectedValues[0]);
            //        foreach (var _item in item.Values)
            //        if (!(DateTime.Parse(_item.ToString()) == dt1))
            //        {
            //            errorItem.Add(CheckMethods.JsonToSafeObject(item.SpecificError));
            //            return;
            //        }
            //    }
            //}
            //catch (Exception)
            //{
            //    errorItem.Add(CheckMethods.JsonToSafeObject(item.SpecificError));
            //}

        }

    }
}