using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.CCA.ScoringRequest.Models
{
    public class OutputRequestModel
    {

        public Guid processBusinessId { get; set; }
        public bool isMustCreateNew { get; set; }
        public int? validityPeriodHours { get; set; }
        public Guid requestId { get; set; }
        public List<Calculateparameter> calculateParameters { get; set; }
        public List<Calculateparameter> searchParameters { get; set; }
        public bool IsMustOverride { get; set; }

        public static OutputRequestModel CreateRequest(InputRequestModel inputRequestModel)
        {
            return new OutputRequestModel()
            {
                processBusinessId = inputRequestModel.ProcessBusinessId,
                isMustCreateNew = inputRequestModel.IsMustCreateNew,
                requestId = inputRequestModel.RequestId,
                validityPeriodHours = inputRequestModel.ValidityPeriodHours,
                searchParameters = inputRequestModel.SearchParameters.Select(p => new Calculateparameter() { name = p.Name, value = p.Value }).ToList(),
                calculateParameters = inputRequestModel.CalculateParameters.Select(p => new Calculateparameter() { name = p.Name, value = p.Value }).ToList(),
                IsMustOverride = inputRequestModel.IsMustOverride
            };
        }
    }


    public class Calculateparameter
    {
        public string name { get; set; }
        public string value { get; set; }
    }
}
