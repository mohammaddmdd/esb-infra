using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure
{
    public class SubscriptionApiModelBuilder
    {
        #region properties & constructors

        private int _id = 26698;
        private int _moduleApiId = 25579;
        private List<SubscriptionApiRuleModel> _subscriptionApiRules = new List<SubscriptionApiRuleModel>();
        private bool _isResponseSignMandatory = false;
        private bool _isRequestEncryptionMandatory = false;
        private bool _isResponseEncryptionMandatory = false;
        private int? _port = null;
        private List<EndPointModel> _endPoints = new List<EndPointModel>();
        private List<BusinessRuleModel> _businessRules = new List<BusinessRuleModel>();

        #endregion

        #region method

        public SubscriptionApiModelBuilder WithId(int id)
        {
            _id = id;
            return this;
        }

        public SubscriptionApiModelBuilder WithModuleApiId(int moduleApiId)
        {
            _moduleApiId = moduleApiId;
            return this;
        }
        public SubscriptionApiModelBuilder WithSubscriptionApiRules(List<SubscriptionApiRuleModel> subscriptionApiRules)
        {
            _subscriptionApiRules = subscriptionApiRules;
            return this;
        }
        public SubscriptionApiModelBuilder WitIsResponseSignMandatory(bool isResponseSignMandatory)
        {
            _isResponseSignMandatory = isResponseSignMandatory;
            return this;
        }
        public SubscriptionApiModelBuilder WithIsRequestEncryptionMandatory(bool isRequestEncryptionMandatory)
        {
            _isRequestEncryptionMandatory = isRequestEncryptionMandatory;
            return this;
        }
        public SubscriptionApiModelBuilder WithIsResponseEncryptionMandatory(bool isResponseEncryptionMandatory)
        {
            _isResponseEncryptionMandatory = isResponseEncryptionMandatory;
            return this;
        }
        public SubscriptionApiModelBuilder WithPort(int port)
        {
            _port = port;
            return this;
        }

        public SubscriptionApiModelBuilder WithEndPoints(List<EndPointModel> endPoints)
        {
            _endPoints = endPoints;
            return this;
        }

        public SubscriptionApiModelBuilder WithBusinessRules(List<BusinessRuleModel> businessRules)
        {
            _businessRules = businessRules;
            return this;
        }


        public SubscriptionApiModel Build()
        {
            return new SubscriptionApiModel
            {
                BusinessRules = _businessRules,
                EndPoints = _endPoints,
                Id = _id,
                IsRequestEncryptionMandatory = _isRequestEncryptionMandatory,
                IsResponseEncryptionMandatory = _isResponseEncryptionMandatory,
                IsResponseSignMandatory = _isResponseSignMandatory,
                ModuleApiId = _moduleApiId,
                Port = _port,
                SubscriptionApiRules = _subscriptionApiRules
            };
        }

        #endregion
    }
}
