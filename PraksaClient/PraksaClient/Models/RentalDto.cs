using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PraksaClient.Models
{
    public class RentalDto
    {
        public Guid Guid { get; set; }
        public Guid MovieGuid { get; set; }
        public Guid MemberGuid { get; set; }
        public string MovieName { get; set; }
        public string MemberName { get; set; }
        public DateTime RentalDate { get; set; }
        public DateTime ReturnDueDate { get; set; }
        public string RentalDateString => RentalDate.ToString("dd.MM.yyyy.");
        public string ReturnDueDateString => ReturnDueDate.ToString("dd.MM.yyyy.");
    }
}
