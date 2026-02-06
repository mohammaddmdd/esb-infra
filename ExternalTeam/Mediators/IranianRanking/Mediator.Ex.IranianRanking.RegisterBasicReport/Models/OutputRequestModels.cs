
namespace Mediator.Ex.IranianRanking.RegisterBasicReport.Models
{
    public class OutputRequest
    {
        /// <summary>
        /// شماره یا شناسه ملی
        /// </summary>
        public string NationalCode { get; set; }


        /// <summary>
        /// کد شعبه ای که از آن درخواست استعلام شده است
        /// </summary>
        public string BranchCode { get; set; }


        /// <summary>
        /// نام کاربری شخصی که درخواست استعلام کرده است (در صورتیکه در سیستم شما تعریف شده است)
        /// </summary>
        public string Username { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;
            return new OutputRequest
            {
                NationalCode = inputRequest.NationalCode,
                BranchCode = inputRequest.BranchCode,
                Username = inputRequest.UserName
            };
        }
    }
}
