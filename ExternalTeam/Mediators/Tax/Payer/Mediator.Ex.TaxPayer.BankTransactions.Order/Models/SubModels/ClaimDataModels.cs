using System;
using System.Globalization;
using System.Linq;
using System;

namespace Mediator.Ex.TaxPayer.BankTransactions.Order.Models.SubModels
{
    public class ClaimData
    {
        #region Properties

        public string RequestId { get; set; }

        public DateTime RequestDateTime { get; set; }

        public string NationalId { get; set; }

        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }

        public int? PageSize { get; set; }

        public int? PageIndex { get; set; }

        public string ReferenceNumber { get; set; }

        #endregion

        #region Set

        public static ClaimData Set(BodyData body, int? pageNumber)
        {
            if (body is null)
                return null;

            PersianCalendar persianCalendar = new();
            return new ClaimData
            {
                RequestId = $"{body.RequestId}-{pageNumber}",
                RequestDateTime = DateTime.Now,
                NationalId = body.NationalCode,
                PageSize = body.PageDetails != null && body.PageDetails.Any() ? body.PageDetails.Where(x=> x.PageIndex == pageNumber).FirstOrDefault().PageSize : body.PageSize,
                PageIndex = pageNumber,
                FromDate = persianCalendar.ToDateTime(int.Parse(body.FromDate.Substring(0, 4))
                                                     , int.Parse(body.FromDate.Substring(4, 2))
                                                     , int.Parse(body.FromDate.Substring(6, 2)), 0, 0, 0, 0),
                ToDate = persianCalendar.ToDateTime(int.Parse(body.ToDate.Substring(0, 4))
                                                    , int.Parse(body.ToDate.Substring(4, 2))
                                                    , int.Parse(body.ToDate.Substring(6, 2)), 0, 0, 0, 0),
                ReferenceNumber = body.ReferenceNumber
            };
        }

        #endregion

        #region SetNotFound

        public static ClaimData SetNotFound(BodyData body)
        {
            if (body is null)
                return null;

            PersianCalendar persianCalendar = new();
            return new ClaimData
            {
                RequestId = $"{body.RequestId}-0",
                RequestDateTime = DateTime.Now,
                NationalId = body.NationalCode,
                PageSize = body.PageSize,
                PageIndex = 0,
                FromDate = persianCalendar.ToDateTime(int.Parse(body.FromDate.Substring(0, 4))
                                                     , int.Parse(body.FromDate.Substring(4, 2))
                                                     , int.Parse(body.FromDate.Substring(6, 2)), 0, 0, 0, 0),
                ToDate = persianCalendar.ToDateTime(int.Parse(body.ToDate.Substring(0, 4))
                                                    , int.Parse(body.ToDate.Substring(4, 2))
                                                    , int.Parse(body.ToDate.Substring(6, 2)), 0, 0, 0, 0),
                ReferenceNumber = body.ReferenceNumber
            };
        }
        #endregion
    }
}
