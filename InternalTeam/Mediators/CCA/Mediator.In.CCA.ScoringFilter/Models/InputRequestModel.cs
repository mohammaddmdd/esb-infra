using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.CCA.ScoringFilter.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        private string _startDate;
        private string _endDate;
        private List<Parameter> _searchParameters;
        private Guid? _processBusinessId;

        [JsonProperty(Required = Required.Always)]
        public Guid ScoringSubscriberBusinessId { get; set; }
        public string StartDate
        {
            get { return _startDate; }
            set { _startDate = string.IsNullOrWhiteSpace(value) ? null : value; }
        }
        public string EndDate
        {
            get { return _endDate; }
            set { _endDate = string.IsNullOrWhiteSpace(value) ? null : value; }
        }
        public List<Parameter> SearchParameters
        {
            get { return _searchParameters; }
            set { _searchParameters = value != null && value.Any() ? value : null; }
        }
        public Guid? ProcessBusinessId
        {
            get { return _processBusinessId; }
            set { _processBusinessId = value == null ? null : value; }
        }
    }

    public class Parameter
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }
}
