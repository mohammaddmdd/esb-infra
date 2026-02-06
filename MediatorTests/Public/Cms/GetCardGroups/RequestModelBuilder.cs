using System.Collections.Generic;
using Mediator.Cms.GetCardGroups;
using MediatorTests.Shared;

namespace MediatorTests.Public.Cms.GetCardGroups
{
    internal class RequestModelBuilder
    {
        #region properties & constructors
        
        private readonly int _firstResult = 12;
        private readonly int _maxResult = 100;
        private readonly bool? _changeCvv2InExtend = true;
        private readonly bool? _isPassShouldBeChanged = false;
        private readonly long? _cardServiceProfileCode = 15452;
        private readonly string _name = Faker.Name.Middle();
        private readonly string _depositType = Faker.Name.Middle();

        private readonly long? _feeProfileCode = 1452;
        private readonly long? _productTypeCode = null;
        private readonly int? _validIntervalForExtendExpireDateFrom = null;
        private readonly int? _validIntervalForExtendExpireDateTo = null;
        private readonly bool? _isActive = null;
        private readonly long? _code = null;
        private readonly long? _parentCode = null;
        
        #endregion

        internal RequestModel BuildValidModel()
        {
            var model = BuildARandomModel();
            AddValidValues(model);
            return model;
        }

        internal RequestModel BuildInValidModel()
        {
            var model = BuildARandomModel();
            AddInValidValues(model);
            return model;
        }

        internal Dictionary<string, string> GetRequestModelAsDictionary()
        {
            return new Dictionary<string, string>
            {
                {"name",  this._name},
                {"firstResult",  this._firstResult.ToString()},
                {"maxResult",  this._maxResult.ToString()},
                {"changeCVV2InExtend",  this._changeCvv2InExtend.ToString()},
                {"isPassShouldBeChanged",  this._isPassShouldBeChanged.ToString()},
                {"cardServiceProfileCode",  this._cardServiceProfileCode.ToString()},
                {"depositType",  this._depositType},
            };
        }

        #region private methods

        private RequestModel BuildARandomModel()
        {
            return new RequestModel
            {
                FirstResult = this._firstResult,
                MaxResult = this._maxResult,
                ChangeCVV2InExtend = this._changeCvv2InExtend,
                IsActive = this._isActive,
                IsPassShouldBeChanged = this._isPassShouldBeChanged,
                CardServiceProfileCode = this._cardServiceProfileCode,
                Code = this._code,
                FeeProfileCode = this._feeProfileCode,
                ParentCode = this._parentCode,
                ProductTypeCode = this._productTypeCode,
                ValidIntervalForExtendExpireDateFrom = this._validIntervalForExtendExpireDateFrom,
                ValidIntervalForExtendExpireDateTo = this._validIntervalForExtendExpireDateTo,
                Name = this._name,
                DepositType = this._depositType
            };
        }

        private void AddInValidValues(RequestModel model)
        {
            model.DefPin1ValidationType = RequestModel.DefPinValidationType_ValidMaxValue + 1;
            model.DefPin2ValidationType = RequestModel.DefPinValidationType_ValidMinValue - 1;
            model.ExtendingCardType = RequestModel.ExtendingCardType_ValidMinValue -1;
        }

        private void AddValidValues(RequestModel model)
        {
            model.DefPin1ValidationType = ValidTestData.GetNullableRandomNumber(
                RequestModel.DefPinValidationType_ValidMinValue, 
                RequestModel.DefPinValidationType_ValidMaxValue);

            model.DefPin2ValidationType = ValidTestData.GetNullableRandomNumber(
                RequestModel.DefPinValidationType_ValidMinValue,
                RequestModel.DefPinValidationType_ValidMaxValue);

            model.ExtendingCardType = ValidTestData.GetNullableRandomNumber(
                RequestModel.ExtendingCardType_ValidMinValue,
                RequestModel.ExtendingCardType_ValidMaxValue);
        }
        
        #endregion
    }
}