using Mediator.In.Core.SearchCarrierChequeState.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace MediatorTests.Public.Core.SearchCarrierChequeState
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
                   AddEmptyNationalCode()

                };
                return data;
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
        }
        private static RequestModel AddEmptyNationalCode()
        {
            return new RequestModel
            {
                NationalCode = ""
            };
        }
        private static RequestModel AddNonNumericNationalCode()
        {
            return new RequestModel
            {
               NationalCode = "abcd"
            };
        }
    }
}
