namespace VideoStoreApp.Application.DTOs
{
    public class RentalDto
    {
        public Guid Guid { get; set; }
        public Guid MovieGuid { get; set; }
        public Guid MemberGuid { get; set; }
        public string? MovieName { get; set; }
        public string? MemberName { get; set; }
        public DateTime RentalDate { get; set; }
        public DateTime ReturnDueDate { get; set; }
    }
}
