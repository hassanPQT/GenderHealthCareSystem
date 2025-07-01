namespace PRN222_Final.Helpers
{
	public interface IEmailHelper
	{
		Task SendEmailAsync(string toEmail, string subject, string body);
	}
}
