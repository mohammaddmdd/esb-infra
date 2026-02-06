namespace IBMProxy.Configs
{
	public class ESBAcceptedCodes
	{
		public List<string> codes { get; set; } = new List<string>();
		public ESBAcceptedCodes(string csvCodes)
		{
			codes = csvCodes.Split(',').ToList();
		}
	}
}
