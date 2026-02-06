using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.ModelBuilders
{
    public class ModuleApiCacheItemSmalModelBuilder
    {
        #region properties & constructors

        private Guid _id = Guid.Parse("9BD00181-7809-4D22-993B-949591A96BB0");
        private string _inputSelectorString= "customernumber";

        #endregion

        #region method

        public ModuleApiCacheItemSmalModelBuilder WithId(Guid id)
        {
            _id = id;
            return this;
        }

        public ModuleApiCacheItemSmalModelBuilder WithInputSelectorString(string inputSelectorString)
        {
            _inputSelectorString = inputSelectorString;
            return this;
        }

        public ModuleApiCacheItemSmalModel Build()
        {
            return new ModuleApiCacheItemSmalModel
            {
                Id = _id,
                InputSelectorString = _inputSelectorString
            };
        }

        #endregion
    }
}
