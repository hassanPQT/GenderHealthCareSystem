namespace PRN222_Final.Helpers
{
	public interface IGoogleMeetService
	{
		Task<string> CreateGoogleMeetLinkAsync(string accessToken, string consultantEmail, DateTime start, DateTime end, string summary);

	}
}
