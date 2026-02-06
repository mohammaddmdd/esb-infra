using Mediator.In.Cms.CancelMacnaCodeForIssueSecondaryCard.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace MediatorTests.Public.Cms.CancelMacnaCodeForIssueSecondaryCard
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
                   AddEmptyCardNumber(),
                   AddEmptyMacnaCode()
                };
                return data;
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel
            {
            };
        }
        private static RequestModel AddEmptyCardNumber()
        {
            return new RequestModel
            {
                CardNumber = "",
                MacnaCode = "i17781"
            };
        }
        private static RequestModel AddEmptyMacnaCode()
        {
            return new RequestModel
            {
                CardNumber = "5022296500004517",
                MacnaCode = ""
            };
        }
    }
}
