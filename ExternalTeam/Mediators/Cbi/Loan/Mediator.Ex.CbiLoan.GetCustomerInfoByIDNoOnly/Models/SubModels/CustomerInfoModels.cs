
namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoOnly.Models.SubModels
{
    public class CustomerInfoResult
    {
        public string Amount;

        public string BnkCD;

        public string BnkName;

        public string BrDT;

        public string BrLoc;

        public string BrNo;

        public string CityCD;

        public string CityName;

        public string CstmrID;

        public string Description;

        public string Message;

        public string FName;

        public string Father;

        public string GhrDT;

        public string IDNo;

        public string IDNo2;

        public string IsarST;

        public string IsarSTEstlmTime;

        public string IsarSTResult;

        public string IsarSTResultCode;

        public string LName;

        public string MarrDT;

        public string MobileNo;

        public string ModifyDT;

        public string RegionCD;

        public string Rejects;

        public string ReqID;

        public string Sex;

        public string ShbCD;

        public string ShbDate;

        public string ShbReceptionDT;

        public string StateCD;

        public string StateName;

        public string Status;

        public string SuggShb;

        public string TehST;

        public string TelNo;

        public string TraceCD;

        public string ZipCD;

        public string Address;

        public string CDate;

        public string CTime;

        public static CustomerInfoResult Create(CustomerInfo customerInfo)
        {
            if (customerInfo is null) return null;

            return new CustomerInfoResult
            {
                Address = customerInfo.address,
                Amount = customerInfo.Amount,
                BnkCD = customerInfo.BnkCD,
                BnkName = customerInfo.BnkName,
                CityCD = customerInfo.CityCD,
                CityName = customerInfo.CityName,
                Description = customerInfo.Description,
                Message = customerInfo.ErrorMsg,
                GhrDT = customerInfo.GhrDT,
                MobileNo = customerInfo.MobileNo,
                ModifyDT = customerInfo.ModifyDT,
                RegionCD = customerInfo.RegionCD,
                Rejects = customerInfo.Rejects,
                ReqID = customerInfo.ReqID,
                ShbCD = customerInfo.ShbCD,
                ShbDate = customerInfo.ShbDate,
                ShbReceptionDT = customerInfo.ShbReceptionDT,
                StateCD = customerInfo.StateCD,
                StateName = customerInfo.StateName,
                Status = customerInfo.Status,
                SuggShb = customerInfo.SuggShb,
                TelNo = customerInfo.TelNo,
                TraceCD = customerInfo.TraceCD,
                ZipCD = customerInfo.ZipCD,
                CDate = customerInfo.cDate,
                CTime = customerInfo.cTime,
                BrDT = customerInfo.BrDT,
                BrLoc = customerInfo.BrLoc,
                BrNo = customerInfo.BrNo,
                CstmrID = customerInfo.CstmrID,
                Father = customerInfo.Father,
                FName = customerInfo.FName,
                IDNo = customerInfo.IDNo,
                IDNo2 = customerInfo.IDNo2,
                IsarST = customerInfo.IsarST,
                IsarSTEstlmTime = customerInfo.IsarSTEstlmTime,
                IsarSTResult = customerInfo.IsarSTResult,
                IsarSTResultCode = customerInfo.IsarSTResultCode,
                LName = customerInfo.LName,
                MarrDT = customerInfo.MarrDT,
                Sex = customerInfo.Sex,
                TehST = customerInfo.Teh_ST,
            };
        }
    }
}
