using AutoMapper;
using FakeItEasy;
using FluentAssertions;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Shared;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Validators;
using System;
using System.Threading.Tasks;
using Xunit;

namespace ServiceBus.ApiGateway.Business.tests.Unit
{
    public class UsedIn_Authentication_Mediators_And_Middleware
    {
        private IBackendCacheService _cacheService = A.Fake<IBackendCacheService>();
        private ClientModel _validClientModel = new ClientModelBuilder().Build();
        private RequestManagerBuilder _requestManagerBuilder = new RequestManagerBuilder();
        private IClientKeyStore _clientKeyStore = A.Fake<IClientKeyStore>();
        public UsedIn_Authentication_Mediators_And_Middleware()
        {
            A.CallTo(() => _cacheService.GetClientByIpAsync(ValidValues.Ip)).Returns(Task.FromResult(_validClientModel));
            _requestManagerBuilder.WithBackendCacheService(_cacheService);

        }

        #region GetClientByIpAsync_Method
        [Fact]
        public async Task If_Client_Exists_In_Cache_Then_It_Should_Returns_It()
        {
            var sut = _requestManagerBuilder.Build();
            
            var actualClientModel = await sut.GetClientByIpAsync(ValidValues.Ip);

            actualClientModel.IsEqual(_validClientModel).Should().Be(true);
        }

        [Fact]
        public async Task If_Client_Not_Exists_In_Cache_Then_It_Should_Fetch_It_From_DataBase()
        {
            var clientDbModel = new DataBaseClientModelBuilder().Build();
            var mapper = A.Fake<IMapper>();
            A.CallTo(() => mapper.Map<ClientModel>(clientDbModel)).Returns(_validClientModel);

            A.CallTo(() => _cacheService.GetClientByIpAsync(ValidValues.Ip)).Returns(Task.FromResult(null as ClientModel));
            var sut = _requestManagerBuilder
                        .WithBackendCacheService(_cacheService)
                        .WithIMapper(mapper)
                        .WithClientFromDataBase(clientDbModel)
                        .Build();

            var actualClientModel = await sut.GetClientByIpAsync(ValidValues.Ip);

            actualClientModel.IsEqual(_validClientModel).Should().Be(true);

        }

        [Fact]
        public async Task If_Client_Not_Exists_In_Cache_And_Found_In_DataBase_Then_It_Should_Update_ClientInfo_In_Cache()
        {
            var clientDbModel = new DataBaseClientModelBuilder().Build();
            var mapper = A.Fake<IMapper>();
            A.CallTo(() => mapper.Map<ClientModel>(clientDbModel)).Returns(_validClientModel);

            A.CallTo(() => _cacheService.GetClientByIpAsync(ValidValues.Ip)).Returns(Task.FromResult(null as ClientModel));
            var sut = _requestManagerBuilder
                        .WithBackendCacheService(_cacheService)
                        .WithIMapper(mapper)
                        .WithClientFromDataBase(clientDbModel)
                        .Build();

            var actualClientModel = await sut.GetClientByIpAsync(ValidValues.Ip);

            A.CallTo(() => _cacheService.AddOrUpdateClientAsync(_validClientModel, _validClientModel.ApiKey, clientDbModel.Id)).MustHaveHappened(1, Times.Exactly);
        }

        [Fact]
        public async Task If_Client_Not_Exists_In_Cache_And_Found_In_DataBase_Then_It_Should_Update_AddOrUpdateClientByIpAsync_In_Cache()
        {
            var clientDbModel = new DataBaseClientModelBuilder().Build();
            var mapper = A.Fake<IMapper>();
            A.CallTo(() => mapper.Map<ClientModel>(clientDbModel)).Returns(_validClientModel);

            A.CallTo(() => _cacheService.GetClientByIpAsync(ValidValues.Ip)).Returns(Task.FromResult(null as ClientModel));
            var sut = _requestManagerBuilder
                        .WithBackendCacheService(_cacheService)
                        .WithIMapper(mapper)
                        .WithClientFromDataBase(clientDbModel)
                        .Build();

            var actualClientModel = await sut.GetClientByIpAsync(ValidValues.Ip);

            A.CallTo(() => _cacheService.AddOrUpdateClientByIpAsync(_validClientModel, ValidValues.Ip)).MustHaveHappened(1, Times.Exactly);
        }


        [Fact]
        public async Task If_Client_Not_Exists_In_Cache_And_In_DataBase_Then_It_Should_throws_ServiceBusClientException()
        {
            A.CallTo(() => _cacheService.GetClientByIpAsync(ValidValues.Ip)).Returns(Task.FromResult(null as ClientModel));
            var sut = _requestManagerBuilder
                        .WithBackendCacheService(_cacheService)
                        .WithClientFromDataBase(null)
                        .Build();

            Func<Task> act = async () =>  await sut.GetClientByIpAsync(ValidValues.Ip);
            await act.Should().ThrowAsync<ServiceBusClientException>().Where(ex => ex.ExceptionMessage.UserMessage == ErrorMessages.NotFoundActiveClient);
        }

        [Fact]
        public async Task If_Client_Found_Then_It_Should_Set_CryptographyRequestPrivateKey_In_CientModel()
        {
            A.CallTo(() => _clientKeyStore.GetClientPrivatKey(_validClientModel.ApiKey)).Returns(ValidValues.PrivateKey);
            var sut = _requestManagerBuilder.WithClientKeyStore(_clientKeyStore).Build();

            var clientModel = await sut.GetClientByIpAsync(ValidValues.Ip);

            clientModel.CryptographyRequestPrivateKey.Should().Be(ValidValues.PrivateKey);
        }
        #endregion

    }
}
