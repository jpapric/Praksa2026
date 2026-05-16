using VideoStoreApp.Application.DTOs;
using VideoStoreApp.Domain;

namespace VideoStoreApp.Application.Interfaces
{
    public interface IVideoStoreService
    {
        List<MovieDto> GetMovies();
        MovieDto GetMovieByName(string name);
        MovieDto AddNewMovie(MovieDto movie);
        MovieDto UpdateMovie(MovieDto movie);
        MovieDto DeleteMovie(Guid guid);
        List<MemberDto> GetMembers();
        MemberDto GetMemberByName(string name);
        MemberDto AddNewMember(MemberDto member);
        MemberDto UpdateMember(MemberDto member);
        MemberDto DeleteMember(Guid guid);
        RentalDto RentMovie(RentalDto rental);
        List<RentalDto> GetRentedMovies();
        List<RentalDto> GetMemberRentals(Guid memberGuid);
        RentalDto ReturnMovie(Guid movieGuid);
    }
}
