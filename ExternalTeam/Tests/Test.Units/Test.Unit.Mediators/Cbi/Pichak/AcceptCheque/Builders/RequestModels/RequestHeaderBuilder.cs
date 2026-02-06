using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Test.Unit.Mediators.Cbi.Pichak.AcceptCheque.Builders
{
    public class RequestHeaderBuilder
    {

        #region PrivateFields

        private readonly string _callerTerminalName = "SomeInternetBank|001";
        private readonly string _callerBranchCode = RandomGenerator.StringMaker.GetNumeric(7);
        private readonly string _callerBranchUserName = "";
        private readonly string _customerAuthStatus = "0";
        private readonly string _apiVersion = "1.2.2";

        #endregion

        public void BuildPichakHeaders(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                { "callerTerminalName", new string[] { _callerTerminalName } },
                { "callerBranchCode", new string[] { _callerBranchCode } },
                { "callerBranchUserName", new string[] { _callerBranchUserName } },
                { "customerAuthStatus", new string[] { _customerAuthStatus } },
                { "apiVersion", new string[] { _apiVersion } }
            };
        }
    }
}
