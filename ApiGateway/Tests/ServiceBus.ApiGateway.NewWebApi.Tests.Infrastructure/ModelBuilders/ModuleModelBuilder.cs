using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure
{
    public class ModuleModelBuilder
    {
        #region properties & constructors

        private int _id= 14362;
        private bool _isActive = true;
        private ModuleType _moduleType = ModuleType.Restful;
        private string _soapTargetNamespace = string.Empty;
        private string _moduleSection= "ApiCache-New";
        private string _name= "ApiCache-New";
        private string _authenticationSchema = "Mediator.Authentication.NoAuth";
        private List<TransformHeaderModel> _transformHeaders = new List<TransformHeaderModel>();
        private List<StaticHeaderModel> _staticHeaders = new List<StaticHeaderModel>();
        private List<SystemHeaderModel> _systemHeaders = new List<SystemHeaderModel>();
        private List<ModuleEndPointModel> _moduleEndPoints = new List<ModuleEndPointModel>();
        private List<ModuleApiModel> _moduleApis = new List<ModuleApiModel>();
        private ModuleApiModel _requestModuleApi;
        private ESBConnectionType _eSBConnectionType = ESBConnectionType.PassThrough;
        private List<StaticValueModel> _staticValues = new List<StaticValueModel>();

        public ModuleModelBuilder()
        {
            _requestModuleApi = new ModuleApiModelBuilder().Build();
        }
        #endregion

        #region method

        public ModuleModelBuilder WithId(int id)
        {
            _id = id;
            return this;
        }

        public ModuleModelBuilder WithIsActive(bool isActive)
        {
            _isActive = isActive;
            return this;
        }
        public ModuleModelBuilder WithModuleType(ModuleType moduleType)
        {
            _moduleType = moduleType;
            return this;
        }

        public ModuleModelBuilder WithSoapTargetNamespace(string soapTargetNamespace)
        {
            _soapTargetNamespace = soapTargetNamespace;
            return this;
        }

        public ModuleModelBuilder WithModuleSection(string moduleSection)
        {
            _moduleSection = moduleSection;
            return this;
        }

        public ModuleModelBuilder WithName(string name)
        {
            _name = name;
            return this;
        }

        public ModuleModelBuilder WithAuthenticationSchema(string authenticationSchema)
        {
            _authenticationSchema = authenticationSchema;
            return this;
        }

        public ModuleModelBuilder WithTransformHeaders(List<TransformHeaderModel> transformHeaders)
        {
            _transformHeaders = transformHeaders;
            return this;
        }

        public ModuleModelBuilder WithStaticHeaders(List<StaticHeaderModel> staticHeaders)
        {
            _staticHeaders = staticHeaders;
            return this;
        }

        public ModuleModelBuilder WithSystemHeaders(List<SystemHeaderModel> systemHeaders)
        {
            _systemHeaders = systemHeaders;
            return this;
        }

        public ModuleModelBuilder WithModuleEndPoints(List<ModuleEndPointModel> moduleEndPoints)
        {
            _moduleEndPoints = moduleEndPoints;
            return this;
        }

        public ModuleModelBuilder WithModuleApis(List<ModuleApiModel> moduleApis)
        {
            _moduleApis = moduleApis;
            return this;
        }

        public ModuleModelBuilder WithRequestModuleApi(ModuleApiModel requestModuleApi)
        {
            _requestModuleApi = requestModuleApi;
            return this;
        }

        public ModuleModelBuilder WithESBConnectionType(ESBConnectionType eSBConnectionType)
        {
            _eSBConnectionType = eSBConnectionType;
            return this;
        }

        public ModuleModelBuilder WithStaticValues(List<StaticValueModel> staticValues)
        {
            _staticValues = staticValues;
            return this;
        }
        
        public ModuleModel Build()
        {
            return new ModuleModel
            {
                AuthenticationSchema = _authenticationSchema,
                ESBConnectionType = _eSBConnectionType,
                Id = _id,
                IsActive = _isActive,
                ModuleApis = _moduleApis,
                ModuleEndPoints = _moduleEndPoints,
                ModuleSection = _moduleSection,
                ModuleType = _moduleType,
                Name = _name,
                RequestModuleApi = _requestModuleApi,
                SoapTargetNamespace = _soapTargetNamespace,
                StaticHeaders = _staticHeaders,
                StaticValues = _staticValues,
                SystemHeaders = _systemHeaders,
                TransformHeaders = _transformHeaders
            };
        }

        #endregion

    }
}
