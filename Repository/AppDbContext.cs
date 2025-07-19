using BussinessObject;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }

        public DbSet<Service> Services { get; set; }
        public DbSet<MedicalHistory> MedicalHistories { get; set; }
        public DbSet<TestResult> TestResults { get; set; }
        public DbSet<TestBooking> TestBookings { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<MenstrualCycle> MenstrualCycles { get; set; }
        public DbSet<Question> Questions { get; set; }

        public DbSet<Slot> Slots { get; set; }
        public DbSet<AppointmentSlots> AppointmentSlots { get; set; }
        public DbSet<Payment> Payments { get; set; }
		protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("User");
                entity.HasKey(e => e.UserId);
                entity.Property(e => e.UserId).HasDefaultValueSql("NEWID()").ValueGeneratedOnAdd();
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.Username).IsUnique();
                entity.Property(e => e.PricePerHour).HasColumnType("decimal(18,2)");

				entity.HasMany(e => e.Blogs)
                      .WithOne(b => b.User)
                      .HasForeignKey(b => b.UserId)
                      .HasConstraintName("FK_Blog_User");
            });


            modelBuilder.Entity<Service>(entity =>
            {
                entity.ToTable("Service");
                entity.HasKey(e => e.ServiceId);
                entity.Property(e => e.ServiceName).IsRequired();
                entity.Property(e => e.ServiceId).HasDefaultValueSql("NEWID()").ValueGeneratedOnAdd();

                //entity.HasMany(s => s.TestResults)
                //      .WithOne(tr => tr.Service)
                //      .HasForeignKey(tr => tr.ServiceId)
                //      .OnDelete(DeleteBehavior.NoAction)
                //      .HasConstraintName("FK_TestResult_Service");



                // Seed data for Service table
                entity.HasData(
                    new Service
                    {
                        ServiceId = Guid.Parse("d220feba-eb1e-47d6-bc88-a044dcd45025"),
                        ServiceName = "HIV Test",
                        Description = "Blood test to detect HIV antibodies or antigens.",
                        Price = 1200000,
                        IsActive = true
                    },
                    new Service
                    {
                        ServiceId = Guid.Parse("92156da3-b20c-4b53-b0e4-748adaea4a75"),
                        ServiceName = "Chlamydia Test",
                        Description = "Urine or swab test to detect Chlamydia infection.",
                        Price = 960000,
                        IsActive = true
                    },
                    new Service
                    {
                        ServiceId = Guid.Parse("c87031b9-f5ea-4494-a2f1-65743f194b8d"),
                        ServiceName = "Gonorrhea Test",
                        Description = "Swab or urine test to diagnose Gonorrhea.",
                        Price = 960000,
                        IsActive = true
                    },
                    new Service
                    {
                        ServiceId = Guid.Parse("2bd04214-d426-49c1-b92c-061ca1057aa2"),
                        ServiceName = "Syphilis Test",
                        Description = "Blood test to detect Syphilis infection.",
                        Price = 1080000,
                        IsActive = true
                    },
                    new Service
                    {
                        ServiceId = Guid.Parse("e4e2e3e2-9c9c-4a8a-9c9e-1a9e8b7c6d5f"),
                        ServiceName = "HPV Test",
                        Description = "Test to detect high-risk types of Human Papillomavirus (HPV).",
                        Price = 1440000,
                        IsActive = true
                    },
                    new Service
                    {
                        ServiceId = Guid.Parse("f6b7d1a3-1234-4f8b-a2cd-3b7d11a8f0b1"),
                        ServiceName = "Hepatitis B Test",
                        Description = "Blood test to check for Hepatitis B infection.",
                        Price = 1320000,
                        IsActive = true
                    },
                    new Service
                    {
                        ServiceId = Guid.Parse("a3b8e2f9-41c6-4fae-87e4-81c2b3d9bfb2"),
                        ServiceName = "Hepatitis C Test",
                        Description = "Blood test to detect Hepatitis C virus antibodies.",
                        Price = 1440000,
                        IsActive = true
                    },
                    new Service
                    {
                        ServiceId = Guid.Parse("db99b2e7-49ad-4b3a-8f23-b4562d1fe913"),
                        ServiceName = "Trichomoniasis Test",
                        Description = "Urine or swab test to diagnose Trichomoniasis infection.",
                        Price = 840000,
                        IsActive = true
                    },
                    new Service
                    {
                        ServiceId = Guid.Parse("d17aa716-1f30-4d7b-9b70-cb33a109c45d"),
                        ServiceName = "Herpes Test",
                        Description = "Blood or lesion test to detect HSV-1 and HSV-2 infections.",
                        Price = 1200000,
                        IsActive = true
                    },
                    new Service
                    {
                        ServiceId = Guid.Parse("cc667c94-e94f-4fc3-b34e-d66b4f8205c9"),
                        ServiceName = "Comprehensive STI Panel",
                        Description = "Full panel testing for common STIs including HIV, Chlamydia, Gonorrhea, and Syphilis.",
                        Price = 3600000,
                        IsActive = true
                    }
                );
            });

            modelBuilder.Entity<MedicalHistory>(entity =>
            {
                entity.ToTable("MedicalHistory");
                entity.HasKey(e => new { e.MedicalHistoryId });


                entity.HasOne(e => e.TestResult)
                        .WithMany(e => e.MedicalHistories)
                        .HasForeignKey(e => e.TestResultId)
                        .HasConstraintName("FK_Medical_TestResult");


            });

            modelBuilder.Entity<TestResult>(entity =>
            {
                entity.ToTable("TestResult");
                entity.HasKey(e => e.TestResultId);
                entity.Property(e => e.TestResultId).HasDefaultValueSql("NEWID()").ValueGeneratedOnAdd();

                entity.Property(e => e.TestName).IsRequired();
                entity.Property(e => e.ResultDetail).IsRequired(false);
                entity.Property(e => e.TestDate).IsRequired();
                entity.Property(e => e.SampleReceivedDate).IsRequired(false);
                entity.Property(e => e.ResultDate).IsRequired(false);
                entity.Property(e => e.Status).IsRequired();

                entity.HasOne(tr => tr.Service)
                      .WithMany(s => s.TestResults)
                      .HasForeignKey(tr => tr.ServiceId)
                      .OnDelete(DeleteBehavior.NoAction)
                      .HasConstraintName("FK_TestResult_Service");

                entity.HasOne(tr => tr.TestBooking)
                .WithMany(tb => tb.TestResults)
                        .HasForeignKey(tr => tr.TestBookingId)
                        .OnDelete(DeleteBehavior.NoAction)
                        .HasConstraintName("FK_TestResult_TestBooking");



            });

            modelBuilder.Entity<TestBooking>(entity =>
            {
                entity.ToTable("TestBooking");
                entity.HasKey(e => e.TestBookingId);
                entity.Property(e => e.TestBookingId).HasDefaultValueSql("NEWID()").ValueGeneratedOnAdd();

                entity.HasOne(e => e.User)
                      .WithMany(u => u.TestBookings)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.NoAction)
                      .HasConstraintName("FK_TestBooking_User");

                entity.HasOne(e => e.Staff)
                    .WithMany(u => u.HandledTestBookings)
                    .HasForeignKey(e => e.StaffId)
                    .OnDelete(DeleteBehavior.NoAction)
                    .HasConstraintName("FK_TestBooking_Staff");


            });

            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.ToTable("Appointment");
                entity.HasKey(e => e.AppointmentId);
                entity.Property(e => e.AppointmentId).HasDefaultValueSql("NEWID()").ValueGeneratedOnAdd();

                entity.HasOne(e => e.User)
                      .WithMany(u => u.Appointments)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.NoAction)
                      .HasConstraintName("FK_Appointment_User");

                entity.HasOne(e => e.Consultant)
                       .WithMany(u => u.ConsultingAppointments)
                       .HasForeignKey(e => e.ConsultantId)
                       .OnDelete(DeleteBehavior.NoAction)
                       .HasConstraintName("FK_Appointment_Consultant");


            });
            modelBuilder.Entity<Slot>(entity =>
            {
                entity.ToTable("Slot");
				entity.HasKey(e => e.SlotId);
                entity.Property(e => e.SlotId).HasDefaultValueSql("NEWID()").ValueGeneratedOnAdd();
			});

            modelBuilder.Entity<AppointmentSlots>(entity =>
            {
                entity.ToTable("AppointmentSlots");
				entity.HasKey(e => new { e.AppointmentId, e.SlotId });

				entity.HasOne(e => e.Appointment)
					  .WithMany(a => a.AppointmentSlots)
					  .HasForeignKey(e => e.AppointmentId)
					  .HasConstraintName("FK_AppointmentSlots_Appointment");

				entity.HasOne(e => e.Slot)
					  .WithMany(s => s.AppointmentSlots)
					  .HasForeignKey(e => e.SlotId)
					  .HasConstraintName("FK_AppointmentSlots_Slot");
			});
          

            modelBuilder.Entity<Blog>(entity =>
            {
                entity.ToTable("Blog");
                entity.HasKey(e => e.BlogId);
                entity.Property(e => e.BlogId).HasDefaultValueSql("NEWID()").ValueGeneratedOnAdd();
                entity.Property(e => e.Tittle).IsRequired();
                entity.Property(e => e.Content).IsRequired();
                entity.HasOne(e => e.User)
                      .WithMany(u => u.Blogs)
                      .HasForeignKey(e => e.UserId)
                      .HasConstraintName("FK_Blog_User");


            });

            modelBuilder.Entity<Feedback>(entity =>
            {
                entity.ToTable("Feedback");
                entity.HasKey(e => e.FeedbackId);
                entity.Property(e => e.FeedbackId).HasDefaultValueSql("NEWID()").ValueGeneratedOnAdd();

                entity.HasOne(e => e.User)
                      .WithMany(u => u.Feedbacks)
                      .HasForeignKey(e => e.UserId)
                      .HasConstraintName("FK_Feedback_User");

                entity.HasOne(f => f.TestBooking)
                      .WithOne(s => s.Feedback)
                       .HasForeignKey<Feedback>(e => e.TestBookingId);
            });

            modelBuilder.Entity<MenstrualCycle>(entity =>
            {
                entity.ToTable("MenstrualCycle");
                entity.HasKey(e => e.MenstrualCycleId);
                entity.Property(e => e.StartDate).IsRequired();
                entity.Property(e => e.MenstrualCycleId).HasDefaultValueSql("NEWID()").ValueGeneratedOnAdd();

                entity.HasOne(e => e.User)
                      .WithMany(u => u.MenstrualCycles)
                      .HasForeignKey(e => e.UserId)
                      .HasConstraintName("FK_MenstrualCycle_User");


            });

            modelBuilder.Entity<Question>(entity =>
            {
                entity.ToTable("Question");
                entity.HasKey(e => e.QuestionId);
                entity.Property(e => e.QuestionId).HasDefaultValueSql("NEWID()").ValueGeneratedOnAdd();
                entity.Property(e => e.Answer).IsRequired(false);
                entity.Property(e => e.AnswerDate).IsRequired(false);

                entity.HasOne(e => e.User)
                      .WithMany(u => u.QuestionsAsked)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.NoAction)
                      .HasConstraintName("FK_Question_User");

                entity.HasOne(e => e.Consultant)
                      .WithMany(u => u.AnsweredQuestions)
                      .HasForeignKey(e => e.ConsultantId)
                      .OnDelete(DeleteBehavior.NoAction)
                      .HasConstraintName("FK_Question_Consultant");

            });

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.ToTable("Payement");
                entity.HasKey(e => e.PaymentId);
                entity.Property(e => e.PaymentId).HasDefaultValueSql("NEWID()").ValueGeneratedOnAdd();
                entity.Property(e => e.AppointmentId).IsRequired(false);
                entity.Property(e => e.TestBookingId).IsRequired(false);

                entity.HasOne(e => e.TestBooking)
                    .WithOne(e => e.Payment)
                    .HasForeignKey<Payment>(e => e.TestBookingId);

                entity.HasOne(e => e.Appointment)
                   .WithOne(e => e.Payment)
                   .HasForeignKey<Payment>(e => e.AppointmentId);
            });
        }
    }
}
