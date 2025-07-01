using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
namespace PRN222_Final.Helpers
{
	public class EmailHelper : IEmailHelper
	{
		private readonly string _fromEmail = "phamquoctuan2112@gmail.com"; // đổi thành email của bạn
		private readonly string _fromPassword = "ooqh fjjt rthj nqen";   // app password (không dùng password thường nếu là Gmail)
		private readonly string _smtpHost = "smtp.gmail.com";
		private readonly int _smtpPort = 587;
		public async Task SendEmailAsync(string toEmail, string subject, string body)
		{
			var client = new SmtpClient(_smtpHost)
			{
				Port = _smtpPort,
				Credentials = new NetworkCredential(_fromEmail, _fromPassword),
				EnableSsl = true
			};

			var mail = new MailMessage(_fromEmail, toEmail, subject, body)
			{
				IsBodyHtml = true
			};

			await client.SendMailAsync(mail);
		}
	}
}
