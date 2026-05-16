using VideoStoreApp.Application.DTOs;
using VideoStoreApp.Domain;

namespace VideoStoreApp.Application
{
    public class ApplicationFactory
    {
        public static List<MovieDto> GetMoviesDtoFromDomain(List<Movie> movies)
        {
            List<MovieDto> result = new List<MovieDto>();

            foreach (Movie movie in movies)
            {
                result.Add(GetMovieDtoFromDomain(movie));
            }

            return result;
        }

        public static MovieDto GetMovieDtoFromDomain(Movie movie)
        {
            if (movie == null) return null;

            return new MovieDto
            {
                Guid = movie.Guid,
                Name = movie.Name ?? string.Empty,
                Genre = movie.Genre ?? string.Empty,
                ReleaseDate = movie.ReleaseDate,
                Status = movie.Status
            };
        }

        public static List<MemberDto> GetMembersDtoFromDomain(List<Member> members)
        {
            List<MemberDto> result = new List<MemberDto>();
            foreach (Member member in members)
            {
                result.Add(GetMemberDtoFromDomain(member));
            }
            return result;
        }

        public static MemberDto GetMemberDtoFromDomain(Member member)
        {
            if (member == null) return null;

            return new MemberDto
            {
                Guid = member.Guid,
                Name = member.Name ?? string.Empty,
                Surname = member.Surname ?? string.Empty,
                Address = member.Address ?? string.Empty,
                Contact = member.Contact ?? string.Empty,
                MembershipStartDate = member.MembershipStartDate
            };
        }

        public static RentalDto GetRentalDtoFromDomain(Rental rental)
        {
            if (rental == null) return null;

            return new RentalDto
            {
                Guid = rental.Guid,
                MovieGuid = rental.MovieGuid,
                MemberGuid = rental.MemberGuid,
                MovieName = rental.MovieName ?? string.Empty,
                MemberName = rental.MemberName ?? string.Empty,
                RentalDate = rental.RentalDate,
                ReturnDueDate = rental.ReturnDueDate
            };
        }
        public static List<RentalDto> GetRentalsDtoFromDomain(List<Rental> rentals)
        {
            if (rentals == null) return new List<RentalDto>();

            return rentals
                .Where(r => r != null)
                .Select(r => GetRentalDtoFromDomain(r))
                .ToList();
        }

    }
}
