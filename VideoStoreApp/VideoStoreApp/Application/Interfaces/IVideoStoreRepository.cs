using VideoStoreApp.Domain;

namespace VideoStoreApp.Application.Interfaces
{
    public interface IVideoStoreRepository
    {
        List<Movie> GetMovies();
        Movie GetMovieByName(string name);
        Movie AddNewMovie(Movie movie);
        Movie UpdateMovie(Movie movie);
        Movie DeleteMovie(Guid guid);
        List<Member> GetMembers();
        Member GetMemberByName(string name);
        Member AddNewMember(Member member);
        Member UpdateMember(Member member);
        Member DeleteMember(Guid guid);
        Rental RentMovie(Rental rental);
        List<Rental> GetRentedMovies();
        List<Rental> GetMemberRentals(Guid memberGuid);
        Rental ReturnMovie(Guid movieGuid);
    }
}
