using System;

namespace PraksaClient.Models
{
    public class MovieDto
    {
        public Guid Guid { get; set; }
        public string Name { get; set; }
        public string Genre { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string ReleaseDateString => ReleaseDate.ToString("dd.MM.yyyy.");
        public bool Status { get; set; }
        public string StatusString => Status ? "Available" : "Rented";
    }
}
