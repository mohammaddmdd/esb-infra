namespace ServiceBus.JobProvider;

public class JobOptions
{
	public string IdentityName { get; set; }

	public string IdentityGroup { get; set; }

	public DateTime StartDateTime { get; set; }

	public DateTime EndDateTime { get; set; }

	public TimeSpan RepeatSchedulInterval { get; set; }

	public string RepeatSchedulCron { get; set; }

	public bool IsRunningMultipleNode { get; set; }
}
