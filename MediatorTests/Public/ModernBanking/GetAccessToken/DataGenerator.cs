using Mediator.In.ModernBanking.GetAccessToken.Models;
using Xunit;

namespace MediatorTests.Public.ModernBanking.GetAccessToken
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
                   AddEmptyGrantType(),
                   AddEmptyClientId(),
                   AddEmptyClientSecret(),
                   AddEmptyUsername(),
                   AddEmptyPassword(),
                };
                return data;
            }
        }
        private static RequestModel AddEmptyModel()
        {
            return new RequestModel();
        }
        private static RequestModel AddEmptyGrantType()
        {
            return new RequestModel
            {
                GrantType = string.Empty,
                ClientId = "123",
                ClientSecret = "123",
                Username = "123",
                Password = "123"
            };
        }
        private static RequestModel AddEmptyClientId()
        {
            return new RequestModel
            {
                GrantType = "123",
                ClientId = string.Empty,
                ClientSecret = "123",
                Username = "123",
                Password = "123"
            };
        }
        private static RequestModel AddEmptyClientSecret()
        {
            return new RequestModel
            {
                GrantType = "123",
                ClientId = "123",
                ClientSecret = string.Empty,
                Username = "123",
                Password = "123"
            };
        }
        private static RequestModel AddEmptyUsername()
        {
            return new RequestModel
            {
                GrantType = "123",
                ClientId = "123",
                ClientSecret = "123",
                Username = string.Empty,
                Password = "123"
            };
        }
        private static RequestModel AddEmptyPassword()
        {
            return new RequestModel
            {
                GrantType = "123",
                ClientId = "123",
                ClientSecret = "123",
                Username = "123",
                Password = string.Empty
            };
        }
    }
}
