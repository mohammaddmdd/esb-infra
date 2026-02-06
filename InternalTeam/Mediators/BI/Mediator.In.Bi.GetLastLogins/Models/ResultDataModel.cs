using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Bi.GetLastLogins.Models
{
    public class ResultData
    {
        public string CustomerNumber { get; set; }
        public string Username { get; set; }
        public string Subsystem { get; set; }
        public string SubsystemName { get; set; }
        public string TransactionDate { get; set; }
        public string ActionTime { get; set; }
        public string IPAddress { get; set; }
        public string IsSuccessful { get; set; }
        public string Description { get; set; }
    }
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
                return null;

            return new ResultDataModel()
            {
                Result = responseModel.Report?.Select(x => new ResultData()
                {
                    CustomerNumber = x.CustomerNumber,
                    Username = x.Username,
                    Subsystem = x.Subsystem,
                    SubsystemName = x.SubsystemName,
                    TransactionDate = x.TransactionDate,
                    ActionTime = x.ActionTime,
                    IPAddress = x.IPAddress,
                    IsSuccessful = x.IsSuccessful,
                    Description = x.Description
                }).ToList()
            };
        }
    }
}