namespace PRN222_Final.Models
{
    public class BookingModels
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public string Note { get; set; }
        public List<Guid> SelectedServices { get; set; } = new List<Guid>();
    }
}
