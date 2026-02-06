using Mediator.In.ModernBanking.SearchMandateTransaction.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace MediatorTests.Public.ModernBanking.SearchMandateTransaction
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
                   AddEmptyPageSize(),
                   AddNonNumericPageSize(),
                   AddEmptyPageNumber(),
                   AddNonNumericPageNumber(),
                   AddNonNumericMandateUniqueNumber(),
                   AddNonNumericUniqueNumber(),
                   AddNonNumericCampaignUniqueNumber(),
                   AddNonNumericOrganizationUniqueNumber(),
                   AddNonNumericAmount(),
                   AddNonNumericTransactionStatus(),
                   AddNotDateFormatFromDate(),
                   AddNotDateFormatToDate()
                };
                return data;
            }
        }

        public static TheoryData<RequestModel> ExceptionInFlowForHeader
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddModel(),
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

        private static RequestModel AddModel()
        {
            return new RequestModel
            {
                PageNumber = "1",
                PageSize = "100"
            };
        }

        private static RequestModel AddEmptyPageSize()
        {
            return new RequestModel
            {
                PageNumber = "1",
                PageSize = ""
            };
        }

        
        private static RequestModel AddNonNumericPageSize()
        {
            return new RequestModel
            {
                PageNumber = "1",
                PageSize = "a"
            };
        }
        private static RequestModel AddEmptyPageNumber()
        {
            return new RequestModel
            {
                PageNumber = "",
                PageSize = "100"
            };
        }


        private static RequestModel AddNonNumericPageNumber()
        {
            return new RequestModel
            {
                PageNumber = "a",
                PageSize = "100"
            };
        }

        private static RequestModel AddNonNumericMandateUniqueNumber()
        {
            return new RequestModel
            {
                PageNumber = "1",
                PageSize = "100",
                MandateUniqueNumber = "a"
            };
        }

        private static RequestModel AddNonNumericUniqueNumber()
        {
            return new RequestModel
            {
                PageNumber = "1",
                PageSize = "100",
                UniqueNumber = "a"
            };
        }

        
       private static RequestModel AddNonNumericCampaignUniqueNumber()
        {
            return new RequestModel
            {
                PageNumber = "1",
                PageSize = "100",
                CampaignUniqueNumber = "a"
            };
        }

        private static RequestModel AddNonNumericOrganizationUniqueNumber()
        {
            return new RequestModel
            {
                PageNumber = "1",
                PageSize = "100",
                OrganizationUniqueNumber = "a"
            };
        }

        private static RequestModel AddNonNumericAmount()
        {
            return new RequestModel
            {
                PageNumber = "1",
                PageSize = "100",
                Amount = "a"
            };
        }

        
        private static RequestModel AddNonNumericTransactionStatus()
        {
            return new RequestModel
            {
                PageNumber = "1",
                PageSize = "100",
                TransactionStatus = "a"
            };
        }
        
        private static RequestModel AddNotDateFormatFromDate()
        {
            return new RequestModel
            {
                PageNumber = "1",
                PageSize = "100",
                FromDate = "1111/44/55"
            };
        }

        private static RequestModel AddNotDateFormatToDate()
        {
            return new RequestModel
            {
                PageNumber = "1",
                PageSize = "100",
                ToDate = "1111/44/55"
            };
        }
    }
}
