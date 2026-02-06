using System;
using IPG.CommonLibrary;

namespace IPG.Gateway.SwitchMessages
{
	public class BillPaymentRM : ReturnMessage
	{
		public new static BillPaymentRM FromXML(string value)
		{
            try
            {
				var result = Serializer.DeserializeObject<BillPaymentRM>(value);
				return result;
			}
			catch (Exception)
            {
				return null;
			}
		}		
	}
}
