namespace VideoStoreApp.Application.DTOs
{
    public class MemberDto
    {
        public Guid Guid { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Address { get; set; }
        public string Contact { get; set; }
        public DateTime MembershipStartDate { get; set; }
    }
}
