namespace VideoStoreApp.Application.DTOs
{
    public class MovieDto
    {
        public Guid Guid { get; set; }
        public string Name { get; set; }
        public string Genre { get; set; }
        public DateTime ReleaseDate { get; set; }
        public bool Status { get; set; }
    }
}
