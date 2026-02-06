using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Bi.GetPersonnelDepartmentInfo
{
    public class FlowTest : MediatorInitializer<Mediator.Bi.GetPersonnelDepartmentInfo.Mediator>
    {
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] {@"{""NationalCode"":""""}"},
             new object[] {@"{""NationalCode"":""04926c7603""}"},
        };

        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""NationalCode"":""0492677603""}");
            var mediatorOptions = await RequestManager.GetMediatorServiceOptions();
            mediatorOptions["PersonnelDepartmentReportKey"] = "test";
            DispatcherMessage.EndPointModel = new EndPointModel
            {
                EndPointUri = "test"
            };
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
  ""Report"": [
    {
      ""PERSONNEL_CODE"": ""2252"",
      ""WORKING_STATUS"": ""1"",
      ""EMPLOYEE_NAME"": ""علي اكبر ملكي اردلاني"",
      ""DEPARTMENT_CODE"": ""164"",
      ""DEPARTMENT_NAME"": ""اداره خزانه داري"",
      ""JOB_NAME"": ""رييس دايره درجه 1"",
      ""BRANCH_CODE"": ""117"",
      ""BRANCH_NAME"": ""مديريت امور مالي و خزانه"",
      ""BRANCH_RESPONSIBILITY"": ""رئيس شعبه"",
      ""BRANCH_ADDRESS"": ""تهران تهران بلوار ميرداماد شماره 430""
    },
    {
      ""PERSONNEL_CODE"": ""2252"",
      ""WORKING_STATUS"": ""1"",
      ""EMPLOYEE_NAME"": ""علي اكبر ملكي اردلاني"",
      ""DEPARTMENT_CODE"": ""164"",
      ""DEPARTMENT_NAME"": ""اداره خزانه داري"",
      ""JOB_NAME"": ""رييس دايره درجه 1"",
      ""BRANCH_CODE"": ""154"",
      ""BRANCH_NAME"": ""اداره حسابداري کل و بودجه"",
      ""BRANCH_RESPONSIBILITY"": ""رئيس شعبه"",
      ""BRANCH_ADDRESS"": ""تهران None25349408355053""
    },
    {
      ""PERSONNEL_CODE"": ""2252"",
      ""WORKING_STATUS"": ""1"",
      ""EMPLOYEE_NAME"": ""علي اكبر ملكي اردلاني"",
      ""DEPARTMENT_CODE"": ""164"",
      ""DEPARTMENT_NAME"": ""اداره خزانه داري"",
      ""JOB_NAME"": ""رييس دايره درجه 1"",
      ""BRANCH_CODE"": ""901"",
      ""BRANCH_NAME"": ""پاياپاي مجازي-مرکزي"",
      ""BRANCH_RESPONSIBILITY"": ""رئيس شعبه"",
      ""BRANCH_ADDRESS"": ""تهران تهران""
    },
    {
      ""PERSONNEL_CODE"": ""2252"",
      ""WORKING_STATUS"": ""1"",
      ""EMPLOYEE_NAME"": ""علي اكبر ملكي اردلاني"",
      ""DEPARTMENT_CODE"": ""164"",
      ""DEPARTMENT_NAME"": ""اداره خزانه داري"",
      ""JOB_NAME"": ""رييس دايره درجه 1"",
      ""BRANCH_CODE"": ""999"",
      ""BRANCH_NAME"": ""واحد پاياپاي"",
      ""BRANCH_RESPONSIBILITY"": ""رئيس شعبه"",
      ""BRANCH_ADDRESS"": ""تهران خ خوردين""
    },
    {
      ""PERSONNEL_CODE"": ""2252"",
      ""WORKING_STATUS"": ""1"",
      ""EMPLOYEE_NAME"": ""علي اكبر ملكي اردلاني"",
      ""DEPARTMENT_CODE"": ""164"",
      ""DEPARTMENT_NAME"": ""اداره خزانه داري"",
      ""JOB_NAME"": ""رييس دايره درجه 1"",
      ""BRANCH_CODE"": ""991"",
      ""BRANCH_NAME"": ""پاياپاي الکترونيکي طرح سما"",
      ""BRANCH_RESPONSIBILITY"": ""رئيس شعبه"",
      ""BRANCH_ADDRESS"": ""تهران 1""
    },
    {
      ""PERSONNEL_CODE"": ""2252"",
      ""WORKING_STATUS"": ""1"",
      ""EMPLOYEE_NAME"": ""علي اكبر ملكي اردلاني"",
      ""DEPARTMENT_CODE"": ""164"",
      ""DEPARTMENT_NAME"": ""اداره خزانه داري"",
      ""JOB_NAME"": ""رييس دايره درجه 1"",
      ""BRANCH_CODE"": ""998"",
      ""BRANCH_NAME"": ""اتاق پاياپاي الکترونيک"",
      ""BRANCH_RESPONSIBILITY"": ""مدير سيستم"",
      ""BRANCH_ADDRESS"": ""تهران ميرداماد-پلاک 424""
    },
    {
     ""PERSONNEL_CODE"": ""2252"",
     ""WORKING_STATUS"": ""1"",
      ""EMPLOYEE_NAME"": ""علي اكبر ملكي اردلاني"",
      ""DEPARTMENT_CODE"": ""164"",
      ""DEPARTMENT_NAME"": ""اداره خزانه داري"",
      ""JOB_NAME"": ""رييس دايره درجه 1"",
      ""BRANCH_CODE"": ""990"",
      ""BRANCH_NAME"": ""پاياپاي الکترونيکي طرح چکاوک"",
      ""BRANCH_RESPONSIBILITY"": ""رئيس شعبه"",
      ""BRANCH_ADDRESS"": ""تهران 1""
    }
  ]
}
";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_WithNoResultData()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""NationalCode"":""0477603""}");
            var mediatorOptions = await RequestManager.GetMediatorServiceOptions();
            mediatorOptions["PersonnelDepartmentReportKey"] = "test";
            DispatcherMessage.EndPointModel = new EndPointModel
            {
                EndPointUri = "test"
            };
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{""Report"": []}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("RsCode :1122", endpointResponse);
        }



        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }

    }
}
