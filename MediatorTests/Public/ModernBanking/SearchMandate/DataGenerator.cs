using Mediator.In.ModernBanking.SearchMandate.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace MediatorTests.Public.ModernBanking.SearchMandate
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
                   AddEmptyPageNumber(),
                   AddNonNumericPageSize(),
                   AddNonNumericPageNumber(),
                   AddNonNumericUniqueNumber(),
                   AddNonNumericRecordStatus(),
                   AddNonNumericCampaignUniqueNumber(),
                   AddNonNumericOrganizationRelationUniqueNumber(),
                   AddNonNumericParentOrganizationUniqueNumber(),
                   AddNonNumericChildOrganizationUniqueNumber(),
                   AddNonNumericNationalCode(),
                   AddNonNumericCustomerNumber(),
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

        private static RequestModel AddModel()
        {
            return new RequestModel
            {
                PageNumber = "1",
                PageSize = "100"
            };
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel
            {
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
        private static RequestModel AddNonNumericUniqueNumber()
        {
            return new RequestModel
            {
                PageNumber = "1",
                PageSize = "100",
                UniqueNumber = "a"
            };
        }

        private static RequestModel AddNonNumericRecordStatus()
        {
            return new RequestModel
            {
                PageNumber = "1",
                PageSize = "100",
                RecordStatus = "a"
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

        private static RequestModel AddNonNumericOrganizationRelationUniqueNumber()
        {
            return new RequestModel
            {
                PageNumber = "1",
                PageSize = "100",
                OrganizationRelationUniqueNumber = "a"
            };
        }

        private static RequestModel AddNonNumericParentOrganizationUniqueNumber()
        {
            return new RequestModel
            {
                PageNumber = "1",
                PageSize = "100",
                ParentOrganizationUniqueNumber = "a"
            };
        }


        private static RequestModel AddNonNumericChildOrganizationUniqueNumber()
        {
            return new RequestModel
            {
                PageNumber = "1",
                PageSize = "100",
                ChildOrganizationUniqueNumber = "a"
            };
        }

        private static RequestModel AddNonNumericNationalCode()
        {
            return new RequestModel
            {
                PageNumber = "1",
                PageSize = "100",
                NationalCode = "a"
            };
        }

        
       private static RequestModel AddNonNumericCustomerNumber()
        {
            return new RequestModel
            {
                PageNumber = "1",
                PageSize = "100",
                CustomerNumber = "a"
            };
        }
        
        private static RequestModel AddNotDateFormatFromDate()
        {
            return new RequestModel
            {
                PageNumber = "1",
                PageSize = "100",
                FromDate = "2423/55/55"
            };
        }

        private static RequestModel AddNotDateFormatToDate()
        {
            return new RequestModel
            {
                PageNumber = "1",
                PageSize = "100",
                ToDate = "2423/55/55"
            };
        }
    }
}
