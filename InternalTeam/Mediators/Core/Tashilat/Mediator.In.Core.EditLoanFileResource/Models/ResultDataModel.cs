using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Core.EditLoanFileResource.Models
{
    public class ResultDataModel
    {
        public string FileNumber { get; set; }
        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                FileNumber = responseModel.FileNumber
            };
        }
    }
}
