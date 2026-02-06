
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.SearchCustomerActivityRelation.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null || response.SearchRelationCustomerVOList == null ||
                response.SearchRelationCustomerVOList.SearchRelationCustomerVO ==null ||
              !response.SearchRelationCustomerVOList.SearchRelationCustomerVO.AnyNotNull())
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = response.SearchRelationCustomerVOList.SearchRelationCustomerVO.Select(x=> new ResultData
                {
                    CustomerNumber = x.CustomerNumber,
                    RelationMessage = x.RelationMessage,
                    RelationSharedCustomerList = x.RelationSharedCustomerVOList?.RelationSharedCustomerVO?.Select(y=> new RelationSharedCustomerList
                    {
                        RelatedBirthDateOrRegisterDate = y.RelatedBirthDateOrRegisterDate,
                        RelatedCertificateNumberOrRegisterNumber = y.RelatedCertificateNumberOrRegisterNumber,
                        RelatedCustomerNumber = y.RelatedCustomerNumber,
                        RelatedFatherName = y.RelatedFatherName,
                        RelatedFirstName = y.RelatedFirstName,
                        RelatedLastName = y.RelatedLastName,
                        RelatedName = y.RelatedName,
                        RelatedCompanyType = y.RelatedCompanyType,
                        RelatedRegisterLocation = y.RelatedRegisterLocation,
                        RelationType = new RelationTypeModel
                        {
                            Code = y.RelationType?.Code,
                            Id = y.RelationType?.Id,
                            Value = y.RelationType?.Value
                        }
                    }).ToList()
                }).ToList()
            };
        }
    }

    public class ResultData
    {
        public string CustomerNumber { get; set; }
        public string RelationMessage { get; set; }
        public List<RelationSharedCustomerList> RelationSharedCustomerList { get; set; }
    }

    public class RelationSharedCustomerList
    {
        public string RelatedCustomerNumber { get; set; }
        public string RelatedCertificateNumberOrRegisterNumber { get; set; }
        public string RelatedBirthDateOrRegisterDate { get; set; }
        public string RelatedFirstName { get; set; }
        public string RelatedLastName { get; set; }
        public string RelatedFatherName { get; set; }
        public string RelatedName { get; set; }
        public string RelatedCompanyType { get; set; }
        public string RelatedRegisterLocation { get; set; }

        public RelationTypeModel RelationType { get; set; }

    }

    public class RelationTypeModel
    {
        public string Code { get; set; }
        public string Value { get; set; }
        public string Id { get; set; }
    }
}
