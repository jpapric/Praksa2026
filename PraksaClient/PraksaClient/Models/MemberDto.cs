using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PraksaClient.Models
{
    public class MemberDto
    {
        public Guid Guid { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Address { get; set; }
        public string Contact { get; set; }
        public DateTime MembershipStartDate { get; set; }
        public string MembershipStartDateString => MembershipStartDate.ToString("dd.MM.yyyy.");
        public string FullName => $"{Name} {Surname}";

    }
}
