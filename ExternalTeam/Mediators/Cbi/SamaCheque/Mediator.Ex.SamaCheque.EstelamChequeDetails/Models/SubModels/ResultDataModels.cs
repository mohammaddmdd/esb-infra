
using System;
using System.Linq;

namespace Mediator.Ex.SamaCheque.EstelamChequeDetails.Models.SubModels
{
    public class ResultData
    {
        public ResultData()
        {
            IDNO = null;
            Name = null;
            NOSbt = null;
            DTSbt = null;
            CDSbt = null;
            ChequeItem = Array.Empty<ChequeResult>();
        }
        public string IDNO { get; set; }
        public string Name { get; set; }
        public string NOSbt { get; set; }
        public string DTSbt { get; set; }
        public string CDSbt { get; set; }
        public ChequeResult[] ChequeItem { get; set; }

        public static ResultData Create(Response response)
        {
            var data = response?.ResultData;
            if (data is null)
                return new ResultData();

            var existCheques = data?.Cheques != null && data.Cheques.Any();
            return new ResultData
            {
                CDSbt = existCheques ? data.Person != null ? data.Person.NationalId : string.Empty : null,
                ChequeItem = existCheques ? data.Cheques.Select(ChequeResult.Create).ToArray() : Array.Empty<ChequeResult>(),
                DTSbt = existCheques ? string.Empty : null,
                IDNO = existCheques ? string.Empty : null,
                Name = existCheques ? data.Person != null ? $"{data.Person?.FirstName} {data.Person?.LastName}" : string.Empty : null,
                NOSbt = existCheques ? string.Empty : null
            };
        }
    }
}
