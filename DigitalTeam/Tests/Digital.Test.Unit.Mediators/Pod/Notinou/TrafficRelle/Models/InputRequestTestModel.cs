using System.Collections.Specialized;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.TrafficRelle.Models
{
    public class InputRequestTest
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

        public static InputRequestTest Create(NameValueCollection nameValueCollection)
        {
            return new InputRequestTest() { To = nameValueCollection["to"], From = nameValueCollection["from"], Text = nameValueCollection["text"] };
        }
    }
}
