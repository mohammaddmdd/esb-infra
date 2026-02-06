using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.PodSpace.PodDownloadFile.Models;
using System;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.PodSpace.PodDownloadFile.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                Hash = RandomGenerator.StringMaker.Get(),
                CheckUserGroupAccess = RandomGenerator.BoolMaker.Get(),
                Password = RandomGenerator.StringMaker.Get(),
                Token = RandomGenerator.StringMaker.Get()
            };
        }

        public static InputRequest BuildValidTokenLessModel()
        {
            return new InputRequest()
            {
                Hash = RandomGenerator.StringMaker.Get(),
                CheckUserGroupAccess = RandomGenerator.BoolMaker.Get(),
                Password = RandomGenerator.StringMaker.Get(),
                Token = string.Empty
            };
        }
    
    }
}
