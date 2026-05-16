namespace VideoStoreApp.Domain
{
    public class Rental
    {
        public Rental(Guid guid, Guid movieGuid, Guid memberGuid, string movieName, string memberName, DateTime rentalDate, DateTime returnDueDate)
        {
            Guid = guid;
            MovieGuid = movieGuid;
            MemberGuid = memberGuid;
            MovieName = movieName;
            MemberName = memberName;
            RentalDate = rentalDate;
            ReturnDueDate = returnDueDate;
        }

        public Rental(Guid guid, Guid movieGuid, Guid memberGuid, DateTime rentalDate, DateTime returnDueDate)
        {
            Guid = guid;
            MovieGuid = movieGuid;
            MemberGuid = memberGuid;
            RentalDate = rentalDate;
            ReturnDueDate = returnDueDate;
        }

        public Guid Guid { get; set; }
        public Guid MovieGuid { get; set; }
        public Guid MemberGuid { get; set; }
        public string MovieName { get; set; }
        public string MemberName { get; set; }
        public DateTime RentalDate { get; set; }
        public DateTime ReturnDueDate { get; set; }
    }
}
