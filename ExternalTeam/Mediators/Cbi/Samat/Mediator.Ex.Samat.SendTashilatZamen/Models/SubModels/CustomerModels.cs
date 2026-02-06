using Mediator.Ex.Samat.SendTashilatZamen.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Samat.SendTashilatZamen.Models.SubModels
{
    public class CustomerInputRequest
    {
        /// <summary>
        /// رشته عددی نوع مشتری
        /// </summary>       
        public string CustomerType { get; set; }

        /// <summary>
        /// شماره ملی
        /// </summary>
        public string NationalCd { get; set; }

        /// <summary>
        /// شناسه اشخاص حقوقي/شماره شناسايي اتباع بيگانه
        /// </summary>        
        public string LegalId { get; set; }

        /// <summary>
        /// شماره شهاب شخص در سيستم نهاب نظام های پرداخت
        /// </summary>        
        public string ShahabCd { get; set; }

        /// <summary>
        /// جنسیت
        /// </summary>       
        public string Sex { get; set; }        
    }
}
