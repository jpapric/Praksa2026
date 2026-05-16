using System.Globalization;

namespace VideoStoreApp.Domain
{
    public class Movie
    {
        public Movie(Guid guid, string name, string genre, DateTime releaseDate, bool status)
        {
            Guid = guid;
            Name = name;
            Genre = genre;
            ReleaseDate = releaseDate;
            Status = status;
        }

        public Guid Guid { get; }
        public string Name { get; }
        public string Genre { get; }
        public DateTime ReleaseDate { get; }
        public bool Status { get; }

        
    }
}
