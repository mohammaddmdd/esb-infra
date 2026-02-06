using System.Collections.Generic;
using System.Linq;
using Mediator.Ex.Samat.SendTashilatGroup.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Samat.SendTashilatGroup.Models.SubModels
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
