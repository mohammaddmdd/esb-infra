using Mediator.In.Core.InquiryInternalCheque.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace MediatorTests.Public.Core.InquiryInternalCheque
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
                   AddEmptySayadId(),
                   AddEmptyNationalCode(),
                   AddNonNumericNationalCode()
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
                NationalCode= "0079863442"
            };
        }

        private static RequestModel AddEmptyNationalCode()
        {
            return new RequestModel
            {
                SayadId="5118000001059105"
            };
        }
        private static RequestModel AddNonNumericNationalCode()
        {
            return new RequestModel
            {
                SayadId = "5118000001059105",
                NationalCode = "aa"
            };
        }

    }
}
