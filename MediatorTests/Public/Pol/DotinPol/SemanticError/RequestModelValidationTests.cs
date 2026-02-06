using MediatorTests.Public.Pol.DotinPol.SemanticError.Helpers;
using MediatorTests.Shared;
using System;
using Xunit;
using Mediator.Pol.PolSemanticError;
using System.Collections.Generic;
using UnitTest.Infrastructure;
using System.Threading.Tasks;
using FluentAssertions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;

namespace MediatorTests.Public.Pol.DotinPol.SemanticError
{
    public class RequestModelValidationTests : MediatorInitializer<Mediator.Pol.PolSemanticError.Mediator>
    {
        
        [Fact]
        public async Task RequiredValues()
        {
            PrereqiuisitProvider.Set(DispatcherMessage);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(RequestModelBuilder.BuildInValidXml());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse.Should().Contain("StatusCode\":400");
        }


        //[Theory]
        //[MemberData(nameof(GetRequestModelPropertiesWithDateType))]
        //public async Task Some_Properties_With_DateType_Should_Not_Be_EmptyAsync(string propertyName)
        //{
        //    PrereqiuisitProvider.Set(DispatcherMessage);
        //    DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(RequestModelBuilder.BuildInvalidRequestModelWithInvalidDates());

        //    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

        //    DispatcherMessage.EndPointResponse.Should().Contain("StatusCode\":400");
        //}

        public static IEnumerable<object[]> GetRequestModelPropertiesWithDateType()
        {
            var instance = new RequestModel();
            return new List<string>
            {
                nameof(instance.FIToFIPmtStsRpt.TransactionInformationAndStatus.AcceptanceDateTime),
                nameof(instance.FIToFIPmtStsRpt.GroupHeader.CreationDateTime),
                nameof(instance.FIToFIPmtStsRpt.TransactionInformationAndStatus.OriginalTransactionReference.InterBankSettlementDate),
                nameof(instance.FIToFIPmtStsRpt.TransactionInformationAndStatus.OriginalTransactionReference.RequestedExecutionDate),
            }.AsMemberData();
        }

    }
}
