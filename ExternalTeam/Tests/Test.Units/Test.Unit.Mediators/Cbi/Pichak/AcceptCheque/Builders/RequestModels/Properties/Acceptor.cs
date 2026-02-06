using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Pichak.AcceptCheque.Builders.RequestModels;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Mediator.Pichak.AcceptCheque.Models;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using AcceptModel = Mediator.Pichak.AcceptCheque.Models.Accept;

namespace Test.Unit.Mediators.Cbi.Pichak.AcceptCheque.Builders.Properties
{
    internal class Acceptor : BaseRequestModelBuilder
    {

        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                return new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(Acceptor)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(Acceptor)}.{nameof(AcceptModel.ShahabId)}", c=>null)
                    })),

                    InputTest.Set(new [] { RsCodeResource.EmptyField.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(Acceptor)}.{nameof(AcceptModel.ShahabId)}", c=>string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(Acceptor)}.{nameof(AcceptModel.ShahabId)}", c=>"123")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(Acceptor)}.{nameof(AcceptModel.IdCode)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.EmptyField.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(Acceptor)}.{nameof(AcceptModel.IdCode)}",c=>string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(Acceptor)}.{nameof(AcceptModel.IdType)}")
                    })),
                };
            }
        }

    }
}
