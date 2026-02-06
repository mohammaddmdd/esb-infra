using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetOwnerAndSignerDeposit.Models
{
    public class ResultDataModel
    {
        public string Topic { get; set; }
        public string TopicCode { get; set; }
        public string CustomerName { get; set; }
        public long CustomerNumber { get; set; }
        public string CustomerType { get; set; }
        public string Nationality { get; set; }
        public string UniversalId { get; set; }
        public string Shahab { get; set; }
        public string Portion { get; set; }
        public string CreateBranchCode { get; set; }
        public string CreateDate { get; set; }
        public string MainCellPhoneNumber { get; set; }
        public string LatinCustomerType { get; set; }

        public List<SharedAddress> Address { get; set; }
        public static List<ResultDataModel> Set(OwnerAndSignerDepositReturnVO responseModel)
        {
            if (responseModel == null)
                return null;
            var result = new List<ResultDataModel>();
            responseModel.OwnerAndSignerDepositVo.OwnerAndSignerDepositVOs.ForEach(x =>
                    result.AddRange(GenerateResultData(x.Topic, x.TopicCode, x.CustomerRelations)));
            return result;
        }

        private static List<ResultDataModel> GenerateResultData(string topic, string topicCode, CustomerRelations customerRelations)
                  {
            return customerRelations.CustomerRelationVO.Select(y => new ResultDataModel
            {
                Topic = topic,
                TopicCode = topicCode,
                CustomerName = y.CustomerName,
                CustomerNumber = y.CustomerNumber,
                CustomerType = y.CustomerType,
                Nationality = y.Nationality,
                UniversalId = y.UniversalId,
                Shahab = y.Shahab,
                Portion = y.Portion,
                CreateBranchCode = y.CreateBranchCode,
                CreateDate = y.CreateDate,
                MainCellPhoneNumber = y.MainCellPhoneNumber,
                Address = y.Address.SharedAddress,
                LatinCustomerType = y.LatinCustomerType
            }).ToList();

        }
    }
}
