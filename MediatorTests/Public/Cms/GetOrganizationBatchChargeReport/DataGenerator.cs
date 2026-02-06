using Mediator.In.Cms.GetOrganizationBatchChargeReport.Models;
using Xunit;

namespace MediatorTests.Public.Cms.GetOrganizationBatchChargeReport
{
    internal class DataGenerator
    {
        public static TheoryData<RequestModel> ExceptionInFlowDataByModel
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddEmptyModel(),
                   AddEmptyCustomerNumber(),
                   AddEmptyChargeDateFrom(),
                   AddEmptyChargeDateTo(),
                   AddInvalidChargeDateFrom(),
                   AddInvalidChargeDateTo()
                };
                return data;
            }
        }
        public static TheoryData<string> ExceptionInFlowDataByString
        {
            get
            {
                var data = new TheoryData<string>()
                {
                   AddNullOrganizationId(),
                   AddNullRoutingAccountId(),
                   AddNullFirstResult(),
                   AddNullMaxResult()
                };
                return data;
            }
        }
        public static TheoryData<string> UnSuccessCmsResponseOutFlowData
        {
            get
            {
                var data = new TheoryData<string>()
                {
                   GenereateResponseWhenInvalidCustomerNumber(),
                   GenereateResponseWhenInvalidOrganizationId(),
                   GenereateResponseWhenOrganizationIdEqualZero()
                };
                return data;
            }
        }

        #region Methods for generate data by model
        private static RequestModel AddEmptyModel()
        {
            return new RequestModel();
        }

        private static RequestModel AddEmptyCustomerNumber()
        {
            return new RequestModel
            {
                CustomerNumber = string.Empty,
                OrganizationId = 61707471,
                RoutingAccountId = 61707469,
                ChargeDateFrom = "1399/01/10",
                ChargeDateTo = "1399/05/12",
                FirstResult = 0,
                MaxResult = 50
            };
        }

        private static RequestModel AddEmptyChargeDateFrom()
        {
            return new RequestModel
            {
                CustomerNumber = "10043",
                OrganizationId = 61707471,
                RoutingAccountId = 61707469,
                ChargeDateFrom = string.Empty,
                ChargeDateTo = "1399/05/12",
                FirstResult = 0,
                MaxResult = 50
            };
        }

        private static RequestModel AddEmptyChargeDateTo()
        {
            return new RequestModel
            {
                CustomerNumber = "10043",
                OrganizationId = 61707471,
                RoutingAccountId = 61707469,
                ChargeDateFrom = "1399/01/10",
                ChargeDateTo = string.Empty,
                FirstResult = 0,
                MaxResult = 50
            };
        }

        private static RequestModel AddInvalidChargeDateFrom()
        {
            return new RequestModel
            {
                CustomerNumber = "10043",
                OrganizationId = 61707471,
                RoutingAccountId = 61707469,
                ChargeDateFrom = "1399/40/40",
                ChargeDateTo = "1399/05/12",
                FirstResult = 0,
                MaxResult = 50
            };
        }

        private static RequestModel AddInvalidChargeDateTo()
        {
            return new RequestModel
            {
                CustomerNumber = "10043",
                OrganizationId = 61707471,
                RoutingAccountId = 61707469,
                ChargeDateFrom = "1399/01/10",
                ChargeDateTo = "1399/40/40",
                FirstResult = 0,
                MaxResult = 50
            };
        }
        #endregion

        #region Methods for generate data by string
        private static string AddNullOrganizationId()
        {
            return @"{
    ""CustomerNumber"": ""10043"",
    ""OrganizationId"": null,
    ""RoutingAccountId"": 61707469,
    ""ChargeDateFrom"": ""1399/01/10"",
    ""ChargeDateTo"": ""1399/05/12"",
    ""FirstResult"": 0,
    ""MaxResult"": 50
}";
        }

        private static string AddNullRoutingAccountId()
        {
            return @"{
    ""CustomerNumber"": ""10043"",
    ""OrganizationId"": 61707471,
    ""RoutingAccountId"": null,
    ""ChargeDateFrom"": ""1399/01/10"",
    ""ChargeDateTo"": ""1399/05/12"",
    ""FirstResult"": 0,
    ""MaxResult"": 50
}";
        }

        private static string AddNullFirstResult()
        {
            return @"{
    ""CustomerNumber"": ""10043"",
    ""OrganizationId"": 61707471,
    ""RoutingAccountId"": 61707469,
    ""ChargeDateFrom"": ""1399/01/10"",
    ""ChargeDateTo"": ""1399/05/12"",
    ""FirstResult"": null,
    ""MaxResult"": 50
}";
        }

        private static string AddNullMaxResult()
        {
            return @"{
    ""CustomerNumber"": ""10043"",
    ""OrganizationId"": 61707471,
    ""RoutingAccountId"": 61707469,
    ""ChargeDateFrom"": ""1399/01/10"",
    ""ChargeDateTo"": ""1399/05/12"",
    ""FirstResult"": 0,
    ""MaxResult"": null
}";
        }
        #endregion

        #region Methods for generate unsuccess CMS response
        private static string GenereateResponseWhenInvalidCustomerNumber()
        {
            return @"<com.fanap.cms.service.valueobjects.OrganizationBatchChargeReport>
<rsCode>InvalidInputData</rsCode>
<serviceRsCode>1</serviceRsCode>
<serviceRsCodeString>Success</serviceRsCodeString>
<inputData>CustomerNumber</inputData>
<message>شماره مشتري نامعتبر است</message>
<coreRSCode></coreRSCode>
<batchChargeList/>
</com.fanap.cms.service.valueobjects.OrganizationBatchChargeReport>";
        }

        private static string GenereateResponseWhenInvalidOrganizationId()
        {
            return @"<com.fanap.cms.service.valueobjects.OrganizationBatchChargeReport>
  <rsCode>InvalidInputData</rsCode>
  <serviceRsCode>1</serviceRsCode>
  <serviceRsCodeString>Success</serviceRsCodeString>
  <inputData>OrganizationId</inputData>
  <message>موسسه بن کارت يافت نشد</message>
  <coreRSCode></coreRSCode>
  <batchChargeList/>
</com.fanap.cms.service.valueobjects.OrganizationBatchChargeReport>";
        }

        private static string GenereateResponseWhenOrganizationIdEqualZero()
        {
            return @"<com.fanap.cms.service.valueobjects.OrganizationBatchChargeReport>
  <rsCode>InvalidInputData</rsCode>
  <serviceRsCode>1</serviceRsCode>
  <serviceRsCodeString>Success</serviceRsCodeString>
  <inputData>RoutingAccountType</inputData>
  <message>نوع حساب موسسه معتبر نيست</message>
  <coreRSCode></coreRSCode>
  <batchChargeList/>
</com.fanap.cms.service.valueobjects.OrganizationBatchChargeReport>";
        }
        #endregion
    }
}
