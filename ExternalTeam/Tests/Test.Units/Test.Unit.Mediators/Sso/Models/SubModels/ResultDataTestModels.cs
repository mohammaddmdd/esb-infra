using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.Sso.Models.SubModels
{
    public class ResultDataTestModel
    {
        public string Guid { get; set; }

        public string RequestId { get; set; }

        public string SignedData { get; set; }

        public static ResultDataTestModel Set(ResponseTest response)
        {
            if (response == null) return null;

            return new ResultDataTestModel
            {
                Guid = response.Guid,
                RequestId = response.RequestId,
                SignedData = response.SignedData
            };
        }
    }
}
