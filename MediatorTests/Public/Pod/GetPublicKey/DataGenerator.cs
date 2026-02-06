using Mediator.In.Pod.GetPublicKey.Models;
using System.Collections.Generic;
using Xunit;

namespace MediatorTests.Public.Pod.GetPublicKey
{
    internal class DataGenerator
    {
        public static TheoryData<InputRequest> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<InputRequest>()
                {
                   AddEmptyModel(),
                   AddEmptyUserIdentity(),
                   AddEmptyUserIdentityType(),
                   AddInvalidUserIdentityType(),
                };
                return data;
            }
        }

        private static InputRequest AddEmptyModel()
        {
            return new InputRequest { };
        }

        private static InputRequest AddEmptyUserIdentity()
        {
            return new InputRequest
            {
                UserIdentityList = new List<UserIdentityList>
                {
                    new UserIdentityList{UserIdentity="", UserIdentityType="NationalCode"}
                }
            };
        }

        private static InputRequest AddEmptyUserIdentityType()
        {
            return new InputRequest
            {
                UserIdentityList = new List<UserIdentityList>
                {
                    new UserIdentityList{UserIdentity="0017568358", UserIdentityType=""}
                }
            };
        }

        private static InputRequest AddInvalidUserIdentityType()
        {
            return new InputRequest
            {
                UserIdentityList = new List<UserIdentityList>
                {
                    new UserIdentityList{UserIdentity="0017568358", UserIdentityType="Invalid"}
                }
            };
        }
    }
}
