using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Samtak.GetShomarehAbzarPardakht.Models;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Samtak.GetShomarehAbzarPardakht.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public ResponseTest ValidModel { get; }
        public ResponseTest InValidModel { get; }
        public ResponseTest NullReturnContentModel { get; }

        public BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
            InValidModel = BuildInvalidModel();
            NullReturnContentModel = BuildNullReturnContentModel();
        }

        private ResponseTest BuildInvalidModel()
        {
            return new ResponseTest
            {
                ErrorList = new List<Models.SubModels.ErrorWarningDTOTest>
                { 
                    new Models.SubModels.ErrorWarningDTOTest
                    { 
                        Code = RandomGenerator.StringMaker.Get(),
                        Dsc= RandomGenerator.StringMaker.Get(),
                        ValidatedValue=RandomGenerator.StringMaker.Get()
                    },
                    new Models.SubModels.ErrorWarningDTOTest
                    {
                        Code = RandomGenerator.StringMaker.Get(),
                        Dsc= RandomGenerator.StringMaker.Get(),
                        ValidatedValue=RandomGenerator.StringMaker.Get()
                    }
                },
                WarningList = new List<Models.SubModels.ErrorWarningDTOTest>
                {
                    new Models.SubModels.ErrorWarningDTOTest
                    {
                        Code = RandomGenerator.StringMaker.Get(),
                        Dsc= RandomGenerator.StringMaker.Get(),
                        ValidatedValue=RandomGenerator.StringMaker.Get()
                    },
                    new Models.SubModels.ErrorWarningDTOTest
                    {
                        Code = RandomGenerator.StringMaker.Get(),
                        Dsc= RandomGenerator.StringMaker.Get(),
                        ValidatedValue=RandomGenerator.StringMaker.Get()
                    }
                },
                ReturnContent = null
            };
        }

        private ResponseTest BuildValidModel()
        {
            return new ResponseTest
            {
                ErrorList = null,
                WarningList = null,
                ReturnContent = RandomGenerator.StringMaker.Get()
            };
        }

        private ResponseTest BuildNullReturnContentModel()
        {
            return new ResponseTest
            {
                ErrorList = null,
                WarningList = null,
                ReturnContent = string.Empty
            };
        }
    }
}
