namespace Mediator.In.Core.LoadDepositByNumberOrIban.Models
{
    public class Currency
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string IsoCode { get; set; }
        public string SwiftCode { get; set; }
        public string State { get; set; }
    }

    public class ResultDataModel
    {
        public string Id { get; set; }
        public string DepositNumber { get; set; }
        public string Iban { get; set; }
        public List<Currency> Currencies { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
                return null;

            return new ResultDataModel
            {
                Iban = responseModel.Iban,
                DepositNumber = responseModel.DepositNumber,
                Id = responseModel.Id,
                Currencies = responseModel?.CurrencyDTO?.CurrencyDTOItems?.Select(x =>
                {
                    return new Currency
                    {
                        Id = x.Id,
                        Name = x.Name,
                        IsoCode = x.IsoCode,
                        SwiftCode = x.SwiftCode,
                        State = x.State,
                    };
                }).ToList()
            };
        }
    }
}


