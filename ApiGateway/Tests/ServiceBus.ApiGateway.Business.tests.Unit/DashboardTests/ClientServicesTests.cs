using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using Xunit;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using FluentAssertions;
using ServiceBus.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Entities;
using FakeItEasy;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Shared;
using ServiceBus.ApiGateway.Core.Business.Cache;
using AutoMapper;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Validators;
using System.Linq;

namespace ServiceBus.ApiGateway.Business.tests.Unit.DashboardTests
{
    public class ClientServicesTests
    {
        #region properties & constructors
        private BaseContext _stubBaseContext = A.Fake<BaseContext>();
        private IDashboardCacheService _cacheService = A.Fake<IDashboardCacheService>();
        private IMapper _mapper = A.Fake<IMapper>();
        private IClientExceptionFactory _exceptionClientFactory = A.Fake<IClientExceptionFactory>();
        #endregion

        #region clientIp services

        #region GetClientIpAsync method 
        [Fact]
        public async Task If_In_GetClientIpAsync__Related_Client_Not_Found_Then_It_Should_Throws_ClientNotFound_ExceptionAsync()
        {
            var clientId = ValidValues.DbId;
            var clientIdStr = ValidValues.DbIdAsStr;
            A.CallTo(() => _exceptionClientFactory.ClientNotFound(clientId))
                            .Returns(new EntityNotFoundException(ValidValues.EntityNotFoundMessage, typeof(Client), clientIdStr));
            var sut = new ClientServiceWrapper(_stubBaseContext, _exceptionClientFactory, _cacheService, _mapper);
            sut.Client = null;

            Func<Task> act = async () => await sut.GetClientIpAsync(clientId);

            await act.Should()
                     .ThrowAsync<EntityNotFoundException>()
                     .Where(ex => ex.EntityId == clientIdStr &&
                                  ex.Entitytype.Name == typeof(Client).Name &&
                                  ex.UserMessage == ValidValues.EntityNotFoundMessage);
        }

        [Fact]
        public async Task If_In_GetClientIpAsync__It_Should_Get_All_Clients_Ips()
        {
            var sut = new ClientServiceWrapper(_stubBaseContext, _exceptionClientFactory, _cacheService, _mapper);
            var clientId = ValidValues.DbId;
            var expectedClientIps = new List<ClientIp> { new ClientIp() { Id = ValidValues.DbId, ClientId = clientId, IpAddress = ValidValues.Ip } };
            sut.Client = new Client() { Id = clientId, ClientIps = expectedClientIps };

            var actualClientIps = await sut.GetClientIpAsync(clientId);

            actualClientIps.IsEqual(expectedClientIps).Should().BeTrue();
        }
        #endregion

        #region AddRangeClientIpAsync method 

        [Fact]
        public async Task If_In_AddRangeClientIpAsync_Related_Client_Not_Found_Then_It_Should_Throws_ClientNotFound_ExceptionAsync()
        {
            var clientId = ValidValues.DbId;
            var clientIdStr = ValidValues.DbIdAsStr;
            var addRangeClientIpModel = new AddRangeClientIpModel()
            {
                ClientId = clientId,
                IpAddresses = new List<string>() { ValidValues.Ip, ValidValues.Ip3 }
            };
            A.CallTo(() => _exceptionClientFactory.ClientNotFound(clientId))
                            .Returns(new EntityNotFoundException(ValidValues.EntityNotFoundMessage, typeof(Client), clientIdStr));
            var sut = new ClientServiceWrapper(_stubBaseContext, _exceptionClientFactory, _cacheService, _mapper);
            sut.Client = null;

            Func<Task> act = async () => await sut.AddRangeClientIpAsync(addRangeClientIpModel);
            
            await act.Should()
                     .ThrowAsync<EntityNotFoundException>()
                     .Where(ex => ex.EntityId == clientIdStr &&
                                  ex.Entitytype.Name == typeof(Client).Name &&
                                  ex.UserMessage == ValidValues.EntityNotFoundMessage);

        }

        [Fact]
        public async Task When_AddRangeClientIpAsync_Called_ClientIps_Should_Contains_Distinct_Of_New_And_Old_Ips()
        {
            var sut = new ClientServiceWrapper(_stubBaseContext, _exceptionClientFactory, _cacheService, _mapper);
            var clientId = ValidValues.DbId;

            var alreadyExistIps = new List<ClientIp>(){
                                           new ClientIp() { Id = 1, ClientId = clientId, IpAddress = ValidValues.Ip },
                                           new ClientIp() { Id = 2, ClientId = clientId, IpAddress = ValidValues.Ip2 }};
            sut.Client = new Client(){ Id = clientId, ClientIps = alreadyExistIps };

            var addRangeClientIpModel = new AddRangeClientIpModel()
            {
                ClientId = clientId,
                IpAddresses = new List<string>() { ValidValues.Ip, ValidValues.Ip3 }
            };

            await sut.AddRangeClientIpAsync(addRangeClientIpModel);

            var expectedIps =  new List<ClientIp>(){
                                                   new ClientIp() { Id = 1, ClientId = clientId, IpAddress = ValidValues.Ip },
                                                   new ClientIp() { Id = 2, ClientId = clientId, IpAddress = ValidValues.Ip2 },
                                                   new ClientIp() { Id = 3, ClientId = clientId, IpAddress = ValidValues.Ip3 }
                                                   };

            sut.Client.ClientIps.Count.Should().Be(3);
            sut.Client.Id.Should().Be(clientId);
            sut.Client.ClientIps.IsEqual(expectedIps);
        }

        [Fact]
        public async Task if_RangeIp_Added_Successfuly_Then_ContextSaveChanges_Should_Called()
        {
            var sut = new ClientServiceWrapper(_stubBaseContext, _exceptionClientFactory, _cacheService, _mapper);
            var clientId = ValidValues.DbId;

            var addRangeClientIpModel = new AddRangeClientIpModel()
            {
                ClientId = clientId,
                IpAddresses = new List<string>() { ValidValues.Ip, ValidValues.Ip3 }
            };

            await sut.AddRangeClientIpAsync(addRangeClientIpModel);

            sut.SaveChangesIsCalled.Should().BeTrue();

        }

        [Fact]
        public async Task if_RangeIp_Added_Successfuly_Then_Old_Client_Data_Should_Remove_From_Cache()
        {
            var sut = new ClientServiceWrapper(_stubBaseContext, _exceptionClientFactory, _cacheService, _mapper);
            var clientId = ValidValues.DbId;

            var addRangeClientIpModel = new AddRangeClientIpModel()
            {
                ClientId = clientId,
                IpAddresses = new List<string>() { ValidValues.Ip, ValidValues.Ip3 }
            };

            await sut.AddRangeClientIpAsync(addRangeClientIpModel);

            A.CallTo(() => _cacheService.RemoveClientAsync(clientId)).MustHaveHappened(1, Times.Exactly);

        }

        #endregion

        #region UpdateClientIpAsync method
        [Fact]
        public async Task If_In_UpdateClientIpAsync__Related_Client_Not_Found_Then_It_Should_Throws_ClientNotFound_ExceptionAsync()
        {
            var clientId = ValidValues.DbId;
            var clientIdStr = ValidValues.DbIdAsStr;
            A.CallTo(() => _exceptionClientFactory.ClientNotFound(clientId))
                            .Returns(new EntityNotFoundException(ValidValues.EntityNotFoundMessage, typeof(Client), clientIdStr));
            var sut = new ClientServiceWrapper(_stubBaseContext, _exceptionClientFactory, _cacheService, _mapper);
            sut.Client = null;

            Func<Task> act = async () => await sut.UpdateClientIpAsync(new ClientIpModel() { ClientId = clientId});

            await act.Should()
                     .ThrowAsync<EntityNotFoundException>()
                     .Where(ex => ex.EntityId == clientIdStr &&
                                  ex.Entitytype.Name == typeof(Client).Name &&
                                  ex.UserMessage == ValidValues.EntityNotFoundMessage);
        }

        [Fact]
        public async Task If_In_UpdateClientIpAsync__Related_Ip_Not_Found_Then_It_Should_Throws_ClientNotFound_ExceptionAsync()
        {
            var clientId = ValidValues.DbId;
            var notExistedClientIpId = 10;
            var clientIpIdStr = "10";
            A.CallTo(() => _exceptionClientFactory.ClientIpNotFound(notExistedClientIpId))
                            .Returns(new EntityNotFoundException(ValidValues.EntityNotFoundMessage, typeof(ClientIp), clientIpIdStr));

            var sut = new ClientServiceWrapper(_stubBaseContext, _exceptionClientFactory, _cacheService, _mapper);
            sut.InitClientAndIpsWithDefaults(clientId, new List<string> { ValidValues.Ip, ValidValues.Ip2 });
            var notExistsIpToUpdate = new ClientIpModel() { Id = notExistedClientIpId, ClientId = clientId, IpAddress = ValidValues.Ip3 };

            Func<Task> act = async () => await sut.UpdateClientIpAsync(notExistsIpToUpdate);

            await act.Should()
                     .ThrowAsync<EntityNotFoundException>()
                     .Where(ex => ex.EntityId == clientIpIdStr &&
                                  ex.Entitytype.Name == typeof(ClientIp).Name &&
                                  ex.UserMessage == ValidValues.EntityNotFoundMessage);
        }

        [Fact]
        public async Task If_In_UpdateClientIpAsync__UpdateData_Cause_IpAddress_Duplication_It_Should_Throw_Exception()
        {
            var clientId = ValidValues.DbId;
            var duplicateIpId = 2;
            var duplicateIipAddress = ValidValues.Ip;
            A.CallTo(() => _exceptionClientFactory.DuplicateIpAddress(duplicateIipAddress))
                            .Returns(new EntityException(duplicateIipAddress, duplicateIipAddress, typeof(ClientIp)));

            var sut = new ClientServiceWrapper(_stubBaseContext, _exceptionClientFactory, _cacheService, _mapper);
            sut.InitClientAndIpsWithDefaults(clientId, new List<string> { ValidValues.Ip, ValidValues.Ip2 });
            var duplicateIpAddressToUpdate = new ClientIpModel() { Id = duplicateIpId, ClientId = clientId, IpAddress = duplicateIipAddress };

            Func<Task> act = async () => await sut.UpdateClientIpAsync(duplicateIpAddressToUpdate);

            await act.Should()
                     .ThrowAsync<EntityException>()
                     .Where(ex => 
                                  ex.Entitytype == typeof(ClientIp) &&
                                  ex.UserMessage.Contains(duplicateIipAddress));
        }

        [Fact]
        public async Task If_In_UpdateClientIpAsync__Related_Ip_Found_Then_Its_IpAddress_Should_Update()
        {
            var clientId = ValidValues.DbId;
            var existedClientIpId = 2;

            var sut = new ClientServiceWrapper(_stubBaseContext, _exceptionClientFactory, _cacheService, _mapper);
            sut.InitClientAndIpsWithDefaults(clientId, new List<string> { ValidValues.Ip, ValidValues.Ip2 });
            var notExistsIpToUpdate = new ClientIpModel() { Id = existedClientIpId, ClientId = clientId, IpAddress = ValidValues.Ip3 };

            await sut.UpdateClientIpAsync(notExistsIpToUpdate);

            sut.Client.ClientIps.Where(ip => ip.Id == existedClientIpId).First().IpAddress.Should().Be(ValidValues.Ip3);
        }

        [Fact]
        public async Task if_ClientIp_Updated_Successfuly_Then_ContextSaveChanges_Should_Called()
        {
            var clientId = ValidValues.DbId;
            var existedClientIpId = 2;

            var sut = new ClientServiceWrapper(_stubBaseContext, _exceptionClientFactory, _cacheService, _mapper);
            sut.InitClientAndIpsWithDefaults(clientId, new List<string> { ValidValues.Ip, ValidValues.Ip2 });
            var notExistsIpToUpdate = new ClientIpModel() { Id = existedClientIpId, ClientId = clientId, IpAddress = ValidValues.Ip3 };

            await sut.UpdateClientIpAsync(notExistsIpToUpdate);

            sut.SaveChangesIsCalled.Should().BeTrue();

        }

        [Fact]
        public async Task if_ClientIp_Updated_Successfuly_Then_Old_Client_Data_Should_Remove_From_Cache()
        {
            var clientId = ValidValues.DbId;
            var existedClientIpId = 2;

            var sut = new ClientServiceWrapper(_stubBaseContext, _exceptionClientFactory, _cacheService, _mapper);
            sut.InitClientAndIpsWithDefaults(clientId, new List<string> { ValidValues.Ip, ValidValues.Ip2 });
            var notExistsIpToUpdate = new ClientIpModel() { Id = existedClientIpId, ClientId = clientId, IpAddress = ValidValues.Ip3 };

            await sut.UpdateClientIpAsync(notExistsIpToUpdate);

            A.CallTo(() => _cacheService.RemoveClientAsync(clientId)).MustHaveHappened(1, Times.Exactly);

        }
        #endregion

        #region DeleteClientIpAsync method
        //todo
        #endregion
        #endregion

        #region Client Services
        //todo
        #endregion
    }
}
