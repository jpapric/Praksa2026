using System.Globalization;

namespace VideoStoreApp.Domain
{
    public class Member
    {
        public Member(Guid guid, string name, string surname, string address, string contact, DateTime membership_Start_Date)
        {
            Guid = guid;
            Name = name;
            Surname = surname;
            Address = address;
            Contact = contact;
            MembershipStartDate = membership_Start_Date;
        }

        public Guid Guid { get; }
        public string Name { get; }
        public string Surname { get; }
        public string Address { get; }
        public string Contact { get; }
        public DateTime MembershipStartDate { get; }

    }
}
