using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding;


namespace BussinessObject
{
   /// <summary>
    /// Role constants for authorization attributes
    /// </summary>
    public static class UserRoles
    {
        public const string USER = "USER";
        public const string STAFF = "STAFF";
        public const string ADMIN = "ADMIN";
        public const string CONSULTANT = "CONSULTANT";
        
        // Role combinations for authorization
        public const string ADMIN_OR_STAFF = "ADMIN,STAFF";
        public const string ADMIN_OR_CONSULTANT = "ADMIN,CONSULTANT";
        public const string STAFF_OR_CONSULTANT = "STAFF,CONSULTANT";
        public const string ALL_STAFF = "ADMIN,STAFF,CONSULTANT";
        public const string USER_OR_ADMIN = "USER,ADMIN";
    }

    public class User
    {
        public User()
        {
            TestBookings = new List<TestBooking>();
            Blogs = new List<Blog>();
            Feedbacks = new List<Feedback>();
            MenstrualCycles = new List<MenstrualCycle>();
            Appointments = new List<Appointment>();
            ConsultingAppointments = new List<Appointment>();
            HandledTestBookings = new List<TestBooking>();
            QuestionsAsked = new List<Question>();
            AnsweredQuestions = new List<Question>();
        }

        [Key]
        public Guid UserId { get; set; }

        [MaxLength(20)]
        public string Username { get; set; }

        public string? FullName { get; set; }
        [Required, MinLength(6), MaxLength(100), RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)[a-zA-Z\d]{6,100}$", ErrorMessage = "Password must be 6-100 characters long and contain at least one uppercase letter, one lowercase letter, and one digit.")]
        public string Password { get; set; }

        public bool? Gender { get; set; }

        [MaxLength(50)]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        [MinLength(10), MaxLength(10), RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be 10 digits long.")]
        public string? PhoneNumber { get; set; }

        [MaxLength(50)]
        public string? Address { get; set; }

        public DateTime? Dob { get; set; }

        public string? Degree { get; set; }

        public string? Image { get; set; }

		public decimal? PricePerHour { get; set; }

		public bool IsDeleted { get; set; }
        public string Role { get; set; }

        [InverseProperty("User")]
        public ICollection<TestBooking>? TestBookings { get; set; }
        public ICollection<Blog>? Blogs { get; set; }
        public ICollection<Feedback>? Feedbacks { get; set; }
        public ICollection<MenstrualCycle>? MenstrualCycles { get; set; }

        [InverseProperty("User")]
        public ICollection<Appointment>? Appointments { get; set; }

        [InverseProperty("Consultant")]
        public ICollection<Appointment>? ConsultingAppointments { get; set; }

        [InverseProperty("Staff")]
        public ICollection<TestBooking>? HandledTestBookings { get; set; }

        [InverseProperty("User")]
        public ICollection<Question>? QuestionsAsked { get; set; }

        [InverseProperty("Consultant")]
        public ICollection<Question>? AnsweredQuestions { get; set; }
    }

}
