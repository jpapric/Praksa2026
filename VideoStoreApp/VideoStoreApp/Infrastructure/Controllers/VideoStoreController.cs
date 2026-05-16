using Microsoft.AspNetCore.Mvc;
using VideoStoreApp.Application.DTOs;
using VideoStoreApp.Application.Interfaces;

namespace VideoStoreApp.Infrastructure.Controllers
{
    [ApiController]
    [Route("api/videoStore")]
    public class VideoStoreController : ControllerBase
    {
        private readonly IVideoStoreService _service;

        public VideoStoreController(IVideoStoreService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetMovies()
        {
            try
            {
                IEnumerable<MovieDto> movies = _service.GetMovies();
                return Ok(movies);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetMovieByName(string name)
        {
            try
            {
                MovieDto movie = _service.GetMovieByName(name);
                if (movie == null)
                    return NotFound($"Movie with name '{name}' not found.");
                return Ok(movie);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult AddNewMovie([FromBody] MovieDto movieDto)
        {
            try
            {
                MovieDto addedMovie = _service.AddNewMovie(movieDto);
                return Ok(addedMovie);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateMovie([FromBody] MovieDto movieDto)
        {
            try
            {
                MovieDto updatedMovie = _service.UpdateMovie(movieDto);
                return Ok(updatedMovie);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpDelete]
        [Route("[action]")]
        public IActionResult DeleteMovie(Guid guid)
        {
            try
            {
                MovieDto deletedMovie = _service.DeleteMovie(guid);
                return Ok(deletedMovie);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetMembers()
        {
            try
            {
                IEnumerable<MemberDto> members = _service.GetMembers();
                return Ok(members);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetMemberByName(string name)
        {
            try
            {
                MemberDto member = _service.GetMemberByName(name);
                if (member == null)
                    return NotFound($"Member with name '{name}' not found.");
                return Ok(member);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult AddNewMember([FromBody] MemberDto memberDto)
        {
            try
            {
                MemberDto memberToAdd = _service.AddNewMember(memberDto);
                return Ok(memberToAdd);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateMember([FromBody] MemberDto memberDto)
        {
            try
            {
                MemberDto updatedMember = _service.UpdateMember(memberDto);
                return Ok(updatedMember);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpDelete]
        [Route("[action]")]
        public IActionResult DeleteMember(Guid guid)
        {
            try
            {
                MemberDto deletedMember = _service.DeleteMember(guid);
                return Ok(deletedMember);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult RentMovie([FromBody] RentalDto rental)
        {
            try
            {
                RentalDto rentMovie = _service.RentMovie(rental);
                return Ok(rentMovie);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetRentedMovies()
        {

            try
            {
                IEnumerable<RentalDto> rentals = _service.GetRentedMovies();
                return Ok(rentals);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult GetMemberRentals(Guid memberGuid)
        {
            try
            {
                List<RentalDto> rentals = _service.GetMemberRentals(memberGuid);
                return Ok(rentals);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult ReturnMovie([FromQuery] Guid movieGuid)
        {
            try
            {
                RentalDto rental = _service.ReturnMovie(movieGuid);
                return Ok(rental);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }
    }
}
