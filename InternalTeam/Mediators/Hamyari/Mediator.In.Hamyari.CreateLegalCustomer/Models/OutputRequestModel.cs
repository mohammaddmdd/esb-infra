using Mediator.In.Hamyari.CreateLegalCustomer.Common;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Hamyari.CreateLegalCustomer.Models
{
    public class OutputRequestModel
    {
        public string customerGroup { get; set; }
        public string registerationLocationCity { get; set; }
        public string country { get; set; }
        public string institute { get; set; }
        public string registeryUnit { get; set; }
        public string economicalSectionCode { get; set; }
        public string assets { get; set; }
        public string nationalCode { get; set; }
        public string registerationNo { get; set; }
        public string name { get; set; }
        public string contactNumber { get; set; }
        public string cellphoneNo { get; set; }
        public string email { get; set; }
        public string hamyarCode { get; set; }
        public AddressModel addressModel { get; set; }
        public List<LegalCustomerRelationModel> legalCustomerRelationModels { get; set; }

        public static string Create(InputRequestModel inputRequestModel)
        {
            return new OutputRequestModel()
            {
                assets = inputRequestModel.Assets,
                cellphoneNo = inputRequestModel.CellphoneNo,
                email = inputRequestModel.Email,
                contactNumber = inputRequestModel.ContactNumber,
                country = inputRequestModel.Country,
                customerGroup = inputRequestModel.CustomerGroup,
                economicalSectionCode = inputRequestModel.EconomicalSectionCode,
                hamyarCode = inputRequestModel.HamyarCode,
                institute = inputRequestModel.Institute,
                name = inputRequestModel.Name,
                nationalCode = inputRequestModel.NationalCode,
                registerationLocationCity = inputRequestModel.RegisterationLocationCity,
                registerationNo = inputRequestModel.RegisterationNo,
                registeryUnit = inputRequestModel.RegisteryUnit,
                addressModel = new AddressModel()
                {
                    alley = inputRequestModel.Address.Alley,
                    cityId = inputRequestModel.Address.CityId,
                    fax = inputRequestModel.Address.Fax,
                    floor = inputRequestModel.Address.Floor,
                    number = inputRequestModel.Address.Number,
                    phone1 = inputRequestModel.Address.Phone,
                    postalCode = inputRequestModel.Address.PostalCode,
                    provinceId = inputRequestModel.Address.ProvinceId,
                    street = inputRequestModel.Address.Street,
                    unit = inputRequestModel.Address.Unit,
                },

                legalCustomerRelationModels = inputRequestModel.LegalCustomerRelations.Select(x => new LegalCustomerRelationModel()
                {
                    customerNumber = x.CustomerNumber,
                    endDate = x.EndDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd HH:mm:ss.fff", "yyyy-MM-ddTHH:mm:ss.fffZ"),
                    relationType = x.RelationType,
                    startDate = x.StartDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd HH:mm:ss.fff", "yyyy-MM-ddTHH:mm:ss.fffZ")
                }).ToList()

            }.ToSafeJson();
        }

        public static void AddHeaderItem(DispatcherMessage dispatcherMessage, InputRequestModel requestModel)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("BankerCode"))
                dispatcherMessage.RequestHeaders.Add("BankerCode", new string[] { requestModel.BankerCode });
            else
                dispatcherMessage.RequestHeaders["BankerCode"] = new[] { requestModel.BankerCode };
        }
    }

    public class AddressModel
    {
        public int cityId { get; set; }
        public int provinceId { get; set; }
        public string street { get; set; }
        public string alley { get; set; }
        public string number { get; set; }
        public string floor { get; set; }
        public string unit { get; set; }
        public string postalCode { get; set; }
        public string phone1 { get; set; }
        public string fax { get; set; }

    }

    public class LegalCustomerRelationModel
    {
        public string customerNumber { get; set; }
        public string relationType { get; set; }
        public string startDate { get; set; }
        public string endDate { get; set; }
    }
}
