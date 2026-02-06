using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Core.AddAutoReceiveInstallment.Models
{
    public class ResultDataModel
    {
        public string FileNumber { get; set; }
        public string[] DepositNumbers { get; set; }
        public static ResultDataModel Set(ResponseModel responseModel)
        {
            return new ResultDataModel()
            {
                FileNumber = responseModel.FilenNmber,
                DepositNumbers = responseModel.DepositNumbers.Split("#")
            };
        }
    }
}
 