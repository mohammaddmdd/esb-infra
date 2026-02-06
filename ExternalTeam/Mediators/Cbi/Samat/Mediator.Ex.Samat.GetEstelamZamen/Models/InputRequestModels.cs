namespace Mediator.Ex.Samat.GetEstelamZamen.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شناسه استعلام
        /// </summary>        
        public string EstlmId { get; set; }

        /// <summary>
        /// نوع شخص ضامن  
        /// (حقیقی/حقوقی/اتباع بیگانه)
        /// </summary>        
        public string ZamenType { get; set; }

        /// <summary>
        /// شماره ملي شخص حقيقي/ شناسه ملي شخص حقوقي/ شناسه اتباع بيگانه (فيدا)
        /// </summary>        
        public string ZamenShenase { get; set; }

        /// <summary>
        /// نام شخص ضامن (حقيقي)
        /// </summary>
        public string ZamenName { get; set; }

        /// <summary>
        /// نام خانوادگي شخص حقيقي/ نام شخص حقوقي
        /// </summary>
        public string ZamenLName { get; set; }
    }   
}
