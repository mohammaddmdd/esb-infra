using Mediator.IPG.GetStatement.Models.SubModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.IPG.GetStatement.Models
{
    public class ResultData
    {
        public string SeqNumber { get; set; }
        public string RefrenceNumber { get; set; }
        public string TransDate { get; set; }
        public List<ResultStatement> Statements { get; set; }

        public static ResultData Set(GetStatementResult response)
        {
            if (response is null)
                return null;

            return new ResultData()
            {
                SeqNumber = response.SeqNumber,
                RefrenceNumber = response.RefrenceNumber,
                Statements = response.ObjArray?.AnyType != null && response.ObjArray.AnyType.Any() ? response.ObjArray.AnyType.Select(ResultStatement.Set).ToList() : null,
                TransDate = response.TransDate,
            };
        }
    }
}
