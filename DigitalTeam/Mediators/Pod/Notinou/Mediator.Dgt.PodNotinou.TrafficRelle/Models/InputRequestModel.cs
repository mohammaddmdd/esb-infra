using System.Collections.Specialized;

namespace Mediator.Dgt.PodNotinou.TrafficRelle.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// سرشماره
        /// </summary>
        public string To { get; set; }

        /// <summary>
        /// شماره کاربر	
        /// </summary>
        public string From { get; set; }

        /// <summary>
        /// متن پیام
        /// </summary>
        public string Text { get; set; }

        public static InputRequest Create(NameValueCollection nameValueCollection)
        {
            return new InputRequest()
            {
                To = nameValueCollection["to"],
                From = nameValueCollection["from"],
                Text = nameValueCollection["text"]
            };
        }
    }
}
