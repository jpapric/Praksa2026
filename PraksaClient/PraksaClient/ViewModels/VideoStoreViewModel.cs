using PraksaClient.Helpers;
using PraksaClient.Models;
using PraksaClient.Proxies;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace PraksaClient.ViewModels
{
    public class VideoStoreViewModel : INotifyPropertyChanged
    {
        private readonly VideoStoreProxy _proxy = new VideoStoreProxy();

        #region ObservableCollections
        public ObservableCollection<MovieDto> Movies { get; } = new ObservableCollection<MovieDto>();
        public ObservableCollection<MemberDto> Members { get; } = new ObservableCollection<MemberDto>();
        public ObservableCollection<RentalDto> RentedMovies { get; } = new ObservableCollection<RentalDto>();
        public ObservableCollection<RentalDto> MemberRentals { get; } = new ObservableCollection<RentalDto>();
        public ObservableCollection<MovieDto> AvailableMovies { get; } = new ObservableCollection<MovieDto>();
        #endregion


        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion


        #region Properties
        private string _searchQuery;
        public string SearchQuery
        {
            get => _searchQuery;
            set
            {
                _searchQuery = value;
                OnPropertyChanged();
            }
        }
        private MovieDto _selectedMovie;
        public MovieDto SelectedMovie
        {
            get => _selectedMovie;
            set { _selectedMovie = value; OnPropertyChanged(); }
        }

        private MemberDto _selectedMember;
        public MemberDto SelectedMember
        {
            get => _selectedMember;
            set { _selectedMember = value; OnPropertyChanged(); }
        }

        private RentalDto _selectedRental;
        public RentalDto SelectedRental
        {
            get => _selectedRental;
            set { _selectedRental = value; OnPropertyChanged(); }
        }

        private MovieDto _newMovie = new MovieDto();
        public MovieDto NewMovie
        {
            get => _newMovie;
            set { _newMovie = value; OnPropertyChanged(); }
        }

        private MemberDto _newMember = new MemberDto();
        public MemberDto NewMember
        {
            get => _newMember;
            set { _newMember = value; OnPropertyChanged(); }
        }

        private RentalDto _newRental = new RentalDto
        {
            RentalDate = DateTime.Today,
            ReturnDueDate = DateTime.Today.AddDays(7)
        };
        public RentalDto NewRental
        {
            get => _newRental;
            set { _newRental = value; OnPropertyChanged(); }
        }
        #endregion

        #region Commands
        public ICommand LoadMoviesCommand { get; }
        public ICommand LoadMembersCommand { get; }
        public ICommand AddNewMovieCommand { get; }
        public ICommand AddNewMemberCommand { get; }
        public ICommand DeleteMovieCommand { get; }
        public ICommand DeleteMemberCommand { get; }
        public ICommand UpdateMovieCommand { get; }
        public ICommand UpdateMemberCommand { get; }
        public ICommand GetMovieByNameCommand { get; }
        public ICommand GetMemberByNameCommand { get; }
        public ICommand LoadRentedMoviesCommand { get; }
        public ICommand LoadMemberRentalsCommand { get; }
        public ICommand ReturnMovieCommand { get; }
        public ICommand RentMovieCommand { get; }
        public ICommand ClearMovieSearchCommand { get; }
        public ICommand ClearMemberSearchCommand { get; }

        #endregion


        #region Constructor
        public VideoStoreViewModel()
        {
            LoadMoviesCommand = new AsyncCommand(LoadMovies);
            LoadMembersCommand = new AsyncCommand(LoadMembers);
            AddNewMovieCommand = new AsyncCommand(AddMovie);
            AddNewMemberCommand = new AsyncCommand(AddMember);
            DeleteMovieCommand = new AsyncCommand(DeleteMovie);
            DeleteMemberCommand = new AsyncCommand(DeleteMember);
            UpdateMovieCommand = new AsyncCommand(UpdateMovie);
            UpdateMemberCommand = new AsyncCommand(UpdateMember);
            GetMovieByNameCommand = new AsyncCommand(GetMovieByName);
            GetMemberByNameCommand = new AsyncCommand(GetMemberByName);
            LoadRentedMoviesCommand = new AsyncCommand(LoadRentedMovies);
            LoadMemberRentalsCommand = new AsyncCommand(LoadMemberRentals);
            RentMovieCommand = new AsyncCommand(RentMovie);
            ReturnMovieCommand = new AsyncCommand(ReturnMovie);
            ClearMovieSearchCommand = new AsyncCommand(ClearMovieSearch);
            ClearMemberSearchCommand = new AsyncCommand(ClearMemberSearch);

        }
        #endregion


        private void RefreshAvailableMovies()
        {
            AvailableMovies.Clear();

            foreach (MovieDto movie in Movies.Where(movie => movie.Status))
            {
                AvailableMovies.Add(movie);
            }
        }

        public async Task LoadRentalsTabData()
        {
            await LoadMovies();
            await LoadMembers();
            await LoadRentedMovies();
        }
        public async Task LoadMoviesTabData()
        {
            await LoadMovies();
        }
        public async Task LoadMembersTabData()
        {
            await LoadMembers();
        }

        #region async methods
        private async Task LoadMovies()
        {
            List<MovieDto> movies = await _proxy.GetMoviesAsync();

            Movies.Clear();
            foreach (MovieDto movie in movies)
            {
                Movies.Add(movie);
            }

            RefreshAvailableMovies();
        }


        private async Task LoadMembers()
        {
            List<MemberDto> members = await _proxy.GetMembersAsync();

            Members.Clear();
            foreach(MemberDto member in members)
            {
                Members.Add(member);
            }
        }

        private async Task AddMovie()
        {
            if (string.IsNullOrWhiteSpace(NewMovie.Name)) return;

            NewMovie.Status = true;

            bool success = await _proxy.AddNewMovieAsync(NewMovie);
            if (success)
            {
                Movies.Add(NewMovie);
                RefreshAvailableMovies();
                NewMovie = new MovieDto();
                LoadMovies();
            }
        }


        private async Task AddMember()
        {
            if (string.IsNullOrWhiteSpace(NewMember.Name)) return;
            if (string.IsNullOrWhiteSpace(NewMember.Surname)) return;
            if(string.IsNullOrWhiteSpace(NewMember.Address)) return;
            if(string.IsNullOrWhiteSpace(NewMember.Contact)) return;
            NewMember.MembershipStartDate = DateTime.UtcNow;

            bool success = await _proxy.AddNewMemberAsync(NewMember);
            if (success)
            {
                Members.Add(NewMember);
                NewMember = new MemberDto();
            }
            LoadMembers();
        }

        private async Task DeleteMovie()
        {
            if (SelectedMovie == null) return;

            try
            {
                await _proxy.DeleteMovieAsync(SelectedMovie.Guid);
                Movies.Remove(SelectedMovie);
                SelectedMovie = null;
                RefreshAvailableMovies();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Delete failed: {ex.Message}");
            }
        }

        private async Task DeleteMember()
        {
            if(SelectedMember == null) return;

            try
            {
                await _proxy.DeleteMemberAsync(SelectedMember.Guid);
                Members.Remove(SelectedMember);
                SelectedMember = null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Delete failed: {ex.Message}");
            }
        }

        private async Task UpdateMovie()
        {
            if (SelectedMovie == null) return;

            try
            {
                await _proxy.UpdateMovieAsync(SelectedMovie);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Update failed: {ex.Message}");
            }
        }

        private async Task UpdateMember()
        {
            if (SelectedMember == null) return;

            try
            {
                await _proxy.UpdateMemberAsync(SelectedMember);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Update failed: {ex.Message}");
            }
        }

        private async Task GetMovieByName()
        {
            if (string.IsNullOrWhiteSpace(SearchQuery)) return;

            try
            {
                List<MovieDto> results = await _proxy.SearchMovieByNameAsync(SearchQuery);
                Movies.Clear();
                foreach (MovieDto movie in results)
                    Movies.Add(movie);
                RefreshAvailableMovies();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Search failed: {ex.Message}");
            }
        }

        private async Task GetMemberByName()
        {
            if (string.IsNullOrWhiteSpace(SearchQuery)) return;

            try
            {
                List<MemberDto> results = await _proxy.SearchMemberByNameAsync(SearchQuery);
                Members.Clear();
                foreach (MemberDto member in results)
                    Members.Add(member);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Search failed: {ex.Message}");
            }
        }

        private async Task LoadRentedMovies()
        {
            List<RentalDto> rentals = await _proxy.GetRentedMoviesAsync();
            RentedMovies.Clear();
            foreach (RentalDto rental in rentals)
                RentedMovies.Add(rental);
        }

        private async Task LoadMemberRentals()
        {
            if (SelectedMember == null) return;

            try
            {
                List<RentalDto> rentals = await _proxy.GetMemberRentalsAsync(SelectedMember.Guid);
                RentedMovies.Clear();
                foreach (RentalDto rental in rentals)
                    RentedMovies.Add(rental);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Load member rentals failed: {ex.Message}");
            }
        }

        private async Task RentMovie()
        {
            if (SelectedMovie == null || SelectedMember == null)
            {
                MessageBox.Show("Please select both a movie and a member.");
                return;
            }

            if (!SelectedMovie.Status)
            {
                MessageBox.Show("This movie is already rented.");
                return;
            }

            if (NewRental.ReturnDueDate < NewRental.RentalDate)
            {
                MessageBox.Show("Return due date cannot be before rental date.");
                return;
            }

            RentalDto rental = new RentalDto
            {
                MovieGuid = SelectedMovie.Guid,
                MemberGuid = SelectedMember.Guid,
                MovieName = SelectedMovie.Name,
                MemberName = $"{SelectedMember.Name} {SelectedMember.Surname}",
                RentalDate = NewRental.RentalDate,
                ReturnDueDate = NewRental.ReturnDueDate
            };

            bool success = await _proxy.RentMovieAsync(rental);
            if (success)
            {
                await LoadRentalsTabData();

                NewRental = new RentalDto
                {
                    RentalDate = DateTime.Today,
                    ReturnDueDate = DateTime.Today.AddDays(7)
                };

                SelectedMovie = null;
                SelectedMember = null;
            }
        }


        private async Task ReturnMovie()
        {
            if (SelectedRental == null) return;

            bool success = await _proxy.ReturnMovieAsync(SelectedRental.MovieGuid);
            if (success)
            {
                await LoadMovies();
                await LoadRentedMovies();
                SelectedRental = null;
            }
        }

        private async Task ClearMovieSearch()
        {
            SearchQuery = "";
            await LoadMovies();
        }

        private async Task ClearMemberSearch()
        {
            SearchQuery = "";
            await LoadMembers();
        }

        #endregion

    }
}


