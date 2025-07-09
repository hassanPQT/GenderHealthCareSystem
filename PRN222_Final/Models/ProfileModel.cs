namespace PRN222_Final.Model
{
    public class ProfileModel
    {
		public Guid Id { get; set; }
		public string? FullName { get; set; }
        public bool? Gender { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }

        public string? Address { get; set; }

        public DateTime? Dob { get; set; }

        public string? Image { get; set; }

		public IFormFile? File { get; set; }

	}
}
