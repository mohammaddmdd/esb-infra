using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.CreateCreditCard
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.CreateCreditCard.Mediator>
    {

        [Fact]
        public async Task Mediator_SuccessFull()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        'CustomerNumber':'10055',
                        'DepositNumber':'1.20.10055.1',
                        'CardAccountGroupCode': '58',
                        'CardGroupCode': '102',
                        'CreditLimit': 50000000,
                        'BranchCode': '1',
                        'GuarantorCustomerNumbers': [],
                        'GuaranteeSerialNumbers': [],
                        'UsedCosts': [],
                        'IsForOthers': [],
                        'FeePayType': 2,
                        'StampCount': 1,
                        'RequestType': 1
                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
                      <rsCode>BusinessException</rsCode>
                      <message>مشتري کارت اعتباري از اين نوع را دارد</message>
                      <inputData>General</inputData>
                      <coreRSCode></coreRSCode>
                    </com.fanap.cms.service.valueobjects.ResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_CustomerNumberEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        'CustomerNumber':'',
                        'DepositNumber':'1.20.10055.1',
                        'CardAccountGroupCode': '58',
                        'CardGroupCode': '102',
                        'CreditLimit': 50000000,
                        'BranchCode': '1',
                        'GuarantorCustomerNumbers': [],
                        'GuaranteeSerialNumbers': [],
                        'UsedCosts': [],
                        'IsForOthers': [],
                        'FeePayType': 2,
                        'StampCount': 1,
                        'RequestType': 1
                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_DepositNumberEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        'CustomerNumber':'10055',
                        'DepositNumber':'',
                        'CardAccountGroupCode': '58',
                        'CardGroupCode': '102',
                        'CreditLimit': 50000000,
                        'BranchCode': '1',
                        'GuarantorCustomerNumbers': [],
                        'GuaranteeSerialNumbers': [],
                        'UsedCosts': [],
                        'IsForOthers': [],
                        'FeePayType': 2,
                        'StampCount': 1,
                        'RequestType': 1
                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_CardAccountGroupCodeEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        'CustomerNumber':'10055',
                        'DepositNumber':'1.20.10055.1',
                        'CardAccountGroupCode': '',
                        'CardGroupCode': '102',
                        'CreditLimit': 50000000,
                        'BranchCode': '1',
                        'GuarantorCustomerNumbers': [],
                        'GuaranteeSerialNumbers': [],
                        'UsedCosts': [],
                        'IsForOthers': [],
                        'FeePayType': 2,
                        'StampCount': 1,
                        'RequestType': 1
                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_CardGroupCodeEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        'CustomerNumber':'10055',
                        'DepositNumber':'1.20.10055.1',
                        'CardAccountGroupCode': '58',
                        'CardGroupCode': '',
                        'CreditLimit': 50000000,
                        'BranchCode': '1',
                        'GuarantorCustomerNumbers': [],
                        'GuaranteeSerialNumbers': [],
                        'UsedCosts': [],
                        'IsForOthers': [],
                        'FeePayType': 2,
                        'StampCount': 1,
                        'RequestType': 1
                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_CreditLimitEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        'CustomerNumber':'10055',
                        'DepositNumber':'1.20.10055.1',
                        'CardAccountGroupCode': '58',
                        'CardGroupCode': '102',
                        'BranchCode': '1',
                        'GuarantorCustomerNumbers': [],
                        'GuaranteeSerialNumbers': [],
                        'UsedCosts': [],
                        'IsForOthers': [],
                        'FeePayType': 2,
                        'StampCount': 1,
                        'RequestType': 1
                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_CreditLimitInvalid_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        'CustomerNumber':'10055',
                        'DepositNumber':'1.20.10055.1',
                        'CardAccountGroupCode': '58',
                        'CardGroupCode': '102',
                        'CreditLimit': 5,
                        'BranchCode': '1',
                        'GuarantorCustomerNumbers': [],
                        'GuaranteeSerialNumbers': [],
                        'UsedCosts': [],
                        'IsForOthers': [],
                        'FeePayType': 2,
                        'StampCount': 1,
                        'RequestType': 1
                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }


        [Fact]
        public async Task Mediator_BranchCodeEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        'CustomerNumber':'10055',
                        'DepositNumber':'1.20.10055.1',
                        'CardAccountGroupCode': '58',
                        'CardGroupCode': '102',
                        'BranchCode': '',
                        'GuarantorCustomerNumbers': [],
                        'GuaranteeSerialNumbers': [],
                        'UsedCosts': [],
                        'IsForOthers': [],
                        'FeePayType': 2,
                        'StampCount': 1,
                        'RequestType': 1
                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_FeePayTypeInvalid_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        'CustomerNumber':'10055',
                        'DepositNumber':'1.20.10055.1',
                        'CardAccountGroupCode': '58',
                        'CardGroupCode': '102',
                        'BranchCode': '1',
                        'GuarantorCustomerNumbers': [],
                        'GuaranteeSerialNumbers': [],
                        'UsedCosts': [],
                        'IsForOthers': [],
                        'FeePayType': 5,
                        'StampCount': 1,
                        'RequestType': 1
                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_StampCountEmtpy_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        'CustomerNumber':'10055',
                        'DepositNumber':'1.20.10055.1',
                        'CardAccountGroupCode': '58',
                        'CardGroupCode': '102',
                        'BranchCode': '1',
                        'GuarantorCustomerNumbers': [],
                        'GuaranteeSerialNumbers': [],
                        'UsedCosts': [],
                        'IsForOthers': [],
                        'FeePayType': 2,
                        'RequestType': 1
                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }


        [Fact]
        public async Task Mediator_RequestTypeInvalid_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        'CustomerNumber':'10055',
                        'DepositNumber':'1.20.10055.1',
                        'CardAccountGroupCode': '58',
                        'CardGroupCode': '102',
                        'BranchCode': '1',
                        'GuarantorCustomerNumbers': [],
                        'GuaranteeSerialNumbers': [],
                        'UsedCosts': [],
                        'IsForOthers': [],
                        'FeePayType': 2,
                        'StampCount': 1,
                        'RequestType': 5
                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }


        [Fact]
        public async Task Mediator_UsedCostsInvalid_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                        'CustomerNumber':'10055',
                        'DepositNumber':'1.20.10055.1',
                        'CardAccountGroupCode': '58',
                        'CardGroupCode': '102',
                        'CreditLimit': 50000000,
                        'BranchCode': '1',
                        'GuarantorCustomerNumbers': [],
                        'GuaranteeSerialNumbers': [],
                        'UsedCosts': [10],
                        'IsForOthers': [],
                        'FeePayType': 2,
                        'StampCount': 1,
                        'RequestType': 1
                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
    }
}
