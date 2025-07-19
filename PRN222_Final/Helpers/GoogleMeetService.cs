using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Calendar.v3;
using Google.Apis.Services;

namespace PRN222_Final.Helpers
{
	public class GoogleMeetService : IGoogleMeetService
	{
		public async Task<string> CreateGoogleMeetLinkAsync(string accessToken, string consultantEmail, DateTime start, DateTime end, string summary)
		{
			var credential = GoogleCredential.FromAccessToken(accessToken);

			var service = new CalendarService(new BaseClientService.Initializer
			{
				HttpClientInitializer = credential,
				ApplicationName = "Your App Name"
			});

			var calendarEvent = new Event
			{
				Summary = summary,
				Start = new EventDateTime
				{
					DateTime = start,
					TimeZone = "Asia/Ho_Chi_Minh"
				},
				End = new	EventDateTime
				{
					DateTime = end,
					TimeZone = "Asia/Ho_Chi_Minh"
				},
				Attendees = new List<EventAttendee>
			{
				new EventAttendee { Email = consultantEmail }
			},
				ConferenceData = new ConferenceData
				{
					CreateRequest = new CreateConferenceRequest
					{
						RequestId = Guid.NewGuid().ToString(),
						ConferenceSolutionKey = new ConferenceSolutionKey
						{
							Type = "hangoutsMeet"
						}
					}
				}
			};

			var request = service.Events.Insert(calendarEvent, "primary");
			request.ConferenceDataVersion = 1;

			var createdEvent = await request.ExecuteAsync();

			return createdEvent.HangoutLink;
		}
	}
}
