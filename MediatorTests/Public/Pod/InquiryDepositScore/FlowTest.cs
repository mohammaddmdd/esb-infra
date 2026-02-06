using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pod.InquiryDepositScore
{
    public class FlowTest : MediatorInitializer<Mediator.Pod.InquiryDepositScore.Mediator>
    {
        [Fact]
        public async Task Mediator_Successfull()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
   'FromDate':'13990101',
    'ToDate':'13990901',
    'CustomerNumber':'1734',
    'ConsideredBlockAmount': 1,
    'MinAmount': 1000000 ,
    'DepositNumber': ''
}");
            var mediatorOptions = await RequestManager.GetMediatorServiceOptions();
            mediatorOptions["DepositScoreReportKey"] = "test";
            DispatcherMessage.EndPointModel = new EndPointModel
            {
                EndPointUri = "test"
            };
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
  'Report': [
    {
      'DataDataSource_SCORE': '0',
      'DataDataSource_DEPOSIT_CLOSE_DATE': '1397/06/15',
      'DataDataSource_DEPOSIT_STATUS': 'بسته',
      'DataDataSource_DEPOSIT_TYPE_NAME': 'گواهي سپرده ويژه سرمايه گذاري يکساله مرحله چهاردهم',
      'DataDataSource_CUSTOMER_NUMBER': '1734',
      'DataDataSource_DEPOSIT_NUMBER': '201.461.1734.2'
    },
    {
      'DataDataSource_SCORE': '5',
      'DataDataSource_DEPOSIT_CLOSE_DATE': '',
      'DataDataSource_DEPOSIT_STATUS': 'باز',
      'DataDataSource_DEPOSIT_TYPE_NAME': 'قرض الحسنه جاري-اشخاص حقيقي',
      'DataDataSource_CUSTOMER_NUMBER': '1734',
      'DataDataSource_DEPOSIT_NUMBER': '201.10.1734.1'
    }
  ]
  }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_IsBadRequest_ReturnUnsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
   'FromDate':'13990501',
    'ToDate':'13990101',
    'CustomerNumber':'1734',
    'ConsideredBlockAmount': 1,
    'MinAmount': 1000.500 ,
    'DepositNumber': ''
}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1038", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_FromDateGreaterThanToDate_ReturnUnsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
   'FromDate':'13990501',
    'ToDate':'13990101',
    'CustomerNumber':'1734',
    'ConsideredBlockAmount': 1,
    'MinAmount': 1000.500 ,
    'DepositNumber': ''
}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1038", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
   'FromDate':'13990501',
    'ToDate':'13990101',
    'CustomerNumber':'2',
    'ConsideredBlockAmount': 1,
    'MinAmount': 1000.500 ,
    'DepositNumber': ''
}");

            DispatcherMessage.EndPointResponse = @"";
            DispatcherMessage.IsSuccessStatusCode = false;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_WithNoResultData()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
   'FromDate':'13990101',
    'ToDate':'13990901',
    'CustomerNumber':'1734',
    'ConsideredBlockAmount': 1,
    'MinAmount': 1000000 ,
    'DepositNumber': ''
}");
            var mediatorOptions = await RequestManager.GetMediatorServiceOptions();
            mediatorOptions["DepositScoreReportKey"] = "test";
            DispatcherMessage.EndPointModel = new EndPointModel
            {
                EndPointUri = "test"
            };
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
  'Report': []
  }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1016", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

    }
}
