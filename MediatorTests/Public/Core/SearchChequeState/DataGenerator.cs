using System;
using System.Collections.Generic;
using System.Text;
using Xunit;
using Mediator.In.Core.SearchChequeState.Models;

namespace MediatorTests.Public.Core.SearchChequeState
{
    internal class DataGenerator
    {
        public static TheoryData<RequestModel> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddEmptyModel(),
                   AddNonNumericNationalCode(),
                   AddEmptyNationalCode(),
                   AddEmptySayadId()

                };
                return data;
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
        }
        private static RequestModel AddEmptySayadId()
        {
            return new RequestModel
            {
                SayadId = "",
                NationalCode = "123"
            };
        }
        private static RequestModel AddEmptyNationalCode()
        {
            return new RequestModel
            {
                SayadId="123",
                NationalCode = ""
            };
        }
        private static RequestModel AddNonNumericNationalCode()
        {
            return new RequestModel
            {
                SayadId = "123",
                NationalCode = "abcd"
            };
        }
    }
}
