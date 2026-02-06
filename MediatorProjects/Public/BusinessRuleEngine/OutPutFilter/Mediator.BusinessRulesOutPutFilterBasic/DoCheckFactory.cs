using System;
using System.Collections.Generic;

namespace Mediator.BusinessRulesOutPutFilterBasic
{
    internal class DoCheckFactory
    {
        private readonly Dictionary<string, Func<IDoCheck>> doCheckList;

        public DoCheckFactory()
        {
            doCheckList = new Dictionary<string, Func<IDoCheck >>();
        }
        public IDoCheck this[string name] => doCheckList.ContainsKey(name) ? doCheckList[name]() : null;

        public void Register(string name, Func<IDoCheck> doCheck)
        {
            if (!doCheckList.ContainsKey(name))
                doCheckList.Add(name, doCheck);

        }

    }
}