using VideoStoreApp.Application.DTOs;
using VideoStoreApp.Application.Interfaces;
using VideoStoreApp.Domain;

namespace VideoStoreApp.Application.Services
{
    public class VideoStoreService : IVideoStoreService
    {

        private IVideoStoreRepository _repository;
        public VideoStoreService(IVideoStoreRepository repository)
        {
            _repository = repository;
        }

        public List<MovieDto> GetMovies()
        {
            return ApplicationFactory.GetMoviesDtoFromDomain(_repository.GetMovies());
        }

        public MovieDto GetMovieByName(string name)
        {
            Movie movie = _repository.GetMovieByName(name);
            return ApplicationFactory.GetMovieDtoFromDomain(movie);
        }

        public MovieDto AddNewMovie(MovieDto movieDto)
        {
            Movie movie = new Movie(Guid.NewGuid(), movieDto.Name, movieDto.Genre, movieDto.ReleaseDate, movieDto.Status);
            Movie addedMovie = _repository.AddNewMovie(movie);
            return ApplicationFactory.GetMovieDtoFromDomain(addedMovie);
        }

        public MovieDto UpdateMovie(MovieDto movieDto)
        {
            Movie movie = new Movie(movieDto.Guid, movieDto.Name, movieDto.Genre, movieDto.ReleaseDate, movieDto.Status);
            Movie updatedMovie = _repository.UpdateMovie(movie);
            return ApplicationFactory.GetMovieDtoFromDomain(updatedMovie);
        }

        public MovieDto DeleteMovie(Guid guid)
        {
            Movie deletedMovie = _repository.DeleteMovie(guid);
            return ApplicationFactory.GetMovieDtoFromDomain(deletedMovie);
        }

        public List<MemberDto> GetMembers()
        {
            return ApplicationFactory.GetMembersDtoFromDomain(_repository.GetMembers());
        }

        public MemberDto GetMemberByName(string name)
        {
            Member member = _repository.GetMemberByName(name);
            return ApplicationFactory.GetMemberDtoFromDomain(member);
        }
        public MemberDto AddNewMember(MemberDto memberDto)
        {
            Member member = new Member(Guid.NewGuid(), memberDto.Name, memberDto.Surname, memberDto.Address, memberDto.Contact, memberDto.MembershipStartDate);
            Member addedMember = _repository.AddNewMember(member);
            return ApplicationFactory.GetMemberDtoFromDomain(addedMember);
        }

        public MemberDto UpdateMember(MemberDto memberDto)
        {
            Member member = new Member(memberDto.Guid, memberDto.Name, memberDto.Surname, memberDto.Address, memberDto.Contact, memberDto.MembershipStartDate);
            Member updatedMember = _repository.UpdateMember(member);
            return ApplicationFactory.GetMemberDtoFromDomain(updatedMember);
        }

        public MemberDto DeleteMember(Guid guid)
        {
            Member deletedMember = _repository.DeleteMember(guid);
            return ApplicationFactory.GetMemberDtoFromDomain(deletedMember);
        }

        public RentalDto RentMovie(RentalDto rentalDto)
        {
            Rental rental = new Rental(
                Guid.NewGuid(),
                rentalDto.MovieGuid,
                rentalDto.MemberGuid,
                rentalDto.RentalDate,
                rentalDto.ReturnDueDate
            );

            Rental addedRental = _repository.RentMovie(rental);
            return ApplicationFactory.GetRentalDtoFromDomain(addedRental);
        }


        public List<RentalDto> GetRentedMovies()
        {
            return ApplicationFactory.GetRentalsDtoFromDomain(_repository.GetRentedMovies());
        }

        public List<RentalDto> GetMemberRentals(Guid memberGuid)
        {
            return ApplicationFactory.GetRentalsDtoFromDomain(_repository.GetMemberRentals(memberGuid));
        }
        public RentalDto ReturnMovie(Guid movieGuid)
        {
            Rental returnedRental = _repository.ReturnMovie(movieGuid);
            return ApplicationFactory.GetRentalDtoFromDomain(returnedRental);
        }
    }
}

