using Newtonsoft.Json;
using PraksaClient.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Input;

namespace PraksaClient.Proxies
{
    public class VideoStoreProxy
    {
        private HttpClient _client;
       
        public VideoStoreProxy()
        {
            string baseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"];

            _client = new HttpClient()
            {
                BaseAddress = new Uri(baseUrl)
            };
        }

        #region Movie Tasks
        public async Task<List<MovieDto>> GetMoviesAsync()
        {
            var response = await _client.GetAsync("GetMovies");
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            List<MovieDto> result = JsonConvert.DeserializeObject<List<MovieDto>>(json);

            return result;
        }

        public async Task<bool> AddNewMovieAsync(MovieDto movie)
        {
            string json = JsonConvert.SerializeObject(movie);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _client.PostAsync("AddNewMovie", content);
            return response.IsSuccessStatusCode;
        }

        public async Task DeleteMovieAsync(Guid guid)
        {
            var response = await _client.DeleteAsync($"DeleteMovie?guid={guid}");
            response.EnsureSuccessStatusCode();
        }

        public async Task<bool> UpdateMovieAsync(MovieDto movie)
        {
            string json = JsonConvert.SerializeObject(movie);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync($"UpdateMovie?guid={movie.Guid}", content);
            response.EnsureSuccessStatusCode();

            return response.IsSuccessStatusCode;
        }

        public async Task<List<MovieDto>> SearchMovieByNameAsync(string name)
        {
            var response = await _client.GetAsync($"GetMovieByName?name={name}");
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            MovieDto result = JsonConvert.DeserializeObject<MovieDto>(json);

            return result != null ? new List<MovieDto> { result } : new List<MovieDto>();
        }
        #endregion

        #region Members Tasks
        public async Task<List<MemberDto>> GetMembersAsync()
        {
            var response = await _client.GetAsync("GetMembers");
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            List<MemberDto> result = JsonConvert.DeserializeObject<List<MemberDto>>(json);

            return result;
        }

        public async Task<bool> AddNewMemberAsync(MemberDto member)
        {
            string json = JsonConvert.SerializeObject(member);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _client.PostAsync("AddNewMember", content);
            return response.IsSuccessStatusCode;
        }

        public async Task DeleteMemberAsync(Guid guid)
        {
            var response = await _client.DeleteAsync($"DeleteMember?guid={guid}");
            response.EnsureSuccessStatusCode();
        }

        public async Task<bool> UpdateMemberAsync(MemberDto member)
        {
            string json = JsonConvert.SerializeObject(member);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync($"UpdateMember?guid={member.Guid}", content);
            response.EnsureSuccessStatusCode();

            return response.IsSuccessStatusCode;
        }

        public async Task<List<MemberDto>> SearchMemberByNameAsync(string name)
        {
            var response = await _client.GetAsync($"GetMemberByName?name={name}");
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            MemberDto result = JsonConvert.DeserializeObject<MemberDto>(json);

            return result != null ? new List<MemberDto> { result } : new List<MemberDto>();
        }
        #endregion

        #region Rentals tasks
        public async Task<List<RentalDto>> GetRentedMoviesAsync()
        {
            var response = await _client.GetAsync("GetRentedMovies");
            response.EnsureSuccessStatusCode();
            string json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<RentalDto>>(json);
        }

        public async Task<List<RentalDto>> GetMemberRentalsAsync(Guid memberGuid)
        {
            var response = await _client.GetAsync($"GetMemberRentals?memberGuid={memberGuid}");
            response.EnsureSuccessStatusCode();
            string json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<RentalDto>>(json);
        }

        public async Task<bool> RentMovieAsync(RentalDto rental)
        {
            string json = JsonConvert.SerializeObject(rental);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _client.PostAsync("RentMovie", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ReturnMovieAsync(Guid movieGuid)
        {
            var response = await _client.PostAsync($"ReturnMovie?movieGuid={movieGuid}", null);
            return response.IsSuccessStatusCode;
        }
        #endregion
    }
}
