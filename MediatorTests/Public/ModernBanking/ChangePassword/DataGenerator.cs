using Mediator.In.ModernBanking.ChangePassword.Models;
using Xunit;

namespace MediatorTests.Public.ModernBanking.ChangePassword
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
                   AddEmptyNewPassword(),
                   AddEmptyOldPassword()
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
        private static RequestModel AddEmptyNewPassword()
        {
            return new RequestModel
            {
                NewPassword = "",
                OldPassword = "123"
            };
        }
        private static RequestModel AddEmptyOldPassword()
        {
            return new RequestModel
            {
                NewPassword = "123",
                OldPassword = ""
            };
        }
        private static RequestModel AddModel()
        {
            return new RequestModel
            {
                NewPassword = "123",
                OldPassword = "123"
            };
        }
    }
}
