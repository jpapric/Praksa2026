using Microsoft.Data.SqlClient;
using System;
using System.Reflection.PortableExecutable;
using VideoStoreApp.Application.DTOs;
using VideoStoreApp.Application.Interfaces;
using VideoStoreApp.Domain;

namespace VideoStoreApp.Infrastructure.Repository
{
    public class VideoStoreRepository : IVideoStoreRepository
    {

        private readonly string _connectionString;

        public VideoStoreRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DbConnectionString");
        }

        public List<Movie> GetMovies()
        {
            List<Movie> result = new List<Movie>();

            string query = "SELECT guid,          " +
                           "       name,          " +
                           "       genre,         " +
                           "       release_date,  " +
                           "       status         " +
                           "FROM movies           ;";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Guid guid = Guid.Parse(reader.GetString(reader.GetOrdinal("guid")));
                string name = reader.GetString(reader.GetOrdinal("name"));
                string genre = reader.GetString(reader.GetOrdinal("genre"));
                DateTime releaseDate = reader.GetDateTime(reader.GetOrdinal("release_date"));
                bool status = reader.GetBoolean(reader.GetOrdinal("status"));

                result.Add(new Movie(guid, name, genre, releaseDate, status));
            }

            connection.Close();

            return result;
        }

        public Movie GetMovieByName(string name)
        {
            Movie result = null;

            string query = "SELECT guid,          " +
                           "       name,          " +
                           "       genre,         " +
                           "       release_date,  " +
                           "       status         " +
                           "FROM movies           " +
                           $"WHERE name = '{name}' ;";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                Guid guid = Guid.Parse(reader.GetString(reader.GetOrdinal("guid")));
                string genre = reader.GetString(reader.GetOrdinal("genre"));
                DateTime releaseDate = reader.GetDateTime(reader.GetOrdinal("release_date"));
                bool status = reader.GetBoolean(reader.GetOrdinal("status"));
                result = new Movie(guid, name, genre, releaseDate, status);
            }

            connection.Close();

            return result;
        }

        public Movie AddNewMovie(Movie movie)
        {
            Movie result = null;
            string query = "INSERT INTO movies (guid, name, genre, release_date, status) " +
                           $"VALUES (@Guid, @Name, @Genre, @ReleaseDate, @Status);";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Guid", movie.Guid);
            command.Parameters.AddWithValue("@Name", movie.Name);
            command.Parameters.AddWithValue("@Genre", movie.Genre);
            command.Parameters.AddWithValue("@ReleaseDate", movie.ReleaseDate);
            command.Parameters.AddWithValue("@Status", movie.Status);

            connection.Open();

            int rowsAffected = command.ExecuteNonQuery();
            if (rowsAffected > 0)
            {
                result = movie;
            }

            connection.Close();

            return result;
        }

        public Movie UpdateMovie(Movie movie)
        {
            Movie result = null;
            string query = "UPDATE movies " +
                $"SET name=@Name, genre=@Genre, release_date=@ReleaseDate, status=@Status " +
                $"WHERE guid=@Guid;";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Guid", movie.Guid);
            command.Parameters.AddWithValue("@Name", movie.Name);
            command.Parameters.AddWithValue("@Genre", movie.Genre);
            command.Parameters.AddWithValue("@ReleaseDate", movie.ReleaseDate);
            command.Parameters.AddWithValue("@Status", movie.Status);

            connection.Open();

            int rowsAffected = command.ExecuteNonQuery();
            if (rowsAffected > 0)
            {
                result = movie;
            }

            connection.Close();

            return result;
        }

        public Movie DeleteMovie(Guid guid)
        {
            Movie result = null;
            string query = "DELETE FROM movies " +
                           $"WHERE guid=@Guid;";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Guid", guid);

            connection.Open();

            int rowsAffected = command.ExecuteNonQuery();
            if (rowsAffected > 0)
            {
                result = new Movie(guid, null, null, DateTime.MinValue, false);
            }

            connection.Close();

            return result;
        }

        public List<Member> GetMembers()
        {
            List<Member> result = new List<Member>();
            string query = "SELECT guid,          " +
                           "       name,          " +
                           "       surname,         " +
                           "       address,         " +
                           "       contact,         " +
                           "       membership_start_date " +
                           "FROM members          ;";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                Guid guid = Guid.Parse(reader.GetString(reader.GetOrdinal("guid")));
                string name = reader.GetString(reader.GetOrdinal("name"));
                string surname = reader.GetString(reader.GetOrdinal("surname"));
                string address = reader.GetString(reader.GetOrdinal("address"));
                string contact = reader.GetString(reader.GetOrdinal("contact"));
                DateTime membership_start_date = reader.GetDateTime(reader.GetOrdinal("membership_start_date"));
                result.Add(new Member(guid, name, surname, address, contact, membership_start_date));
            }

            connection.Close();

            return result;
        }

        public Member GetMemberByName(string name)
        {
            Member result = null;

            string query = "SELECT guid,          " +
                           "       name,          " +
                           "       surname,         " +
                           "       address,         " +
                           "       contact,         " +
                           "       membership_start_date " +
                           "FROM members          " +
                           $"WHERE name = '{name}' ;";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                Guid guid = Guid.Parse(reader.GetString(reader.GetOrdinal("guid")));
                string surname = reader.GetString(reader.GetOrdinal("surname"));
                string address = reader.GetString(reader.GetOrdinal("address"));
                string contact = reader.GetString(reader.GetOrdinal("contact"));
                DateTime membership_start_date = reader.GetDateTime(reader.GetOrdinal("membership_start_date"));
                result = new Member(guid, name, surname, address, contact, membership_start_date);
            }

            connection.Close();

            return result;
        }

        public Member AddNewMember(Member member)
        {
            Member result = null;

            string query = "INSERT INTO members (guid, name, surname, address, contact, membership_start_date) " +
                           $"VALUES (@Guid, @Name, @Surname, @Address, @Contact, @MembershipStartDate);";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Guid", member.Guid);
            command.Parameters.AddWithValue("@Name", member.Name);
            command.Parameters.AddWithValue("@Surname", member.Surname);
            command.Parameters.AddWithValue("@Address", member.Address);
            command.Parameters.AddWithValue("@Contact", member.Contact);
            command.Parameters.AddWithValue("@MembershipStartDate", member.MembershipStartDate);

            connection.Open();

            int rowsAffected = command.ExecuteNonQuery();
            if (rowsAffected > 0)
            {
                result = member;
            }

            connection.Close();

            return result;
        }

        public Member UpdateMember(Member member)
        {
            Member result = null;

            string query = "UPDATE members " +
                $"SET name=@Name, surname=@Surname, address=@Address, contact=@Contact, membership_start_date=@MembershipStartDate " +
                $"WHERE guid=@Guid;";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Guid", member.Guid);
            command.Parameters.AddWithValue("@Name", member.Name);
            command.Parameters.AddWithValue("@Surname", member.Surname);
            command.Parameters.AddWithValue("@Address", member.Address);
            command.Parameters.AddWithValue("@Contact", member.Contact);
            command.Parameters.AddWithValue("@MembershipStartDate", member.MembershipStartDate);

            connection.Open();

            int rowsAffected = command.ExecuteNonQuery();
            if (rowsAffected > 0)
            {
                result = member;
            }

            connection.Close();

            return result;
        }

        public Member DeleteMember(Guid guid)
        {
            Member result = null;
            string query = "DELETE FROM members " +
                           $"WHERE guid=@Guid;";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Guid", guid);

            connection.Open();

            int rowsAffected = command.ExecuteNonQuery();
            if (rowsAffected > 0)
            {
                result = new Member(guid, null, null, null, null, DateTime.MinValue);
            }

            connection.Close();

            return result;
        }

        public Rental RentMovie(Rental rental)
        {
            string query = @"INSERT INTO Rentals (member_id, movie_id, rental_date, return_due_date)
                     SELECT mem.member_id, m.movie_id, @RentalDate, @ReturnDueDate
                     FROM Members mem, Movies m
                     WHERE mem.guid = @MemberGuid AND m.guid = @MovieGuid;
                     UPDATE Movies SET status = 0 WHERE guid = @MovieGuid;";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@MemberGuid", rental.MemberGuid);
            command.Parameters.AddWithValue("@MovieGuid", rental.MovieGuid);
            command.Parameters.AddWithValue("@RentalDate", rental.RentalDate);
            command.Parameters.AddWithValue("@ReturnDueDate", rental.ReturnDueDate);

            connection.Open();
            int rowsAffected = command.ExecuteNonQuery();
            connection.Close();

            return rowsAffected > 0 ? rental : null;
        }

        public List<Rental> GetRentedMovies()
        {
            List<Rental> result = new List<Rental>();
            string query = @"SELECT r.rental_id, m.guid AS movie_guid, mem.guid AS member_guid,
                     m.name AS movie_name, mem.name + ' ' + mem.surname AS member_name,
                     r.rental_date, r.return_due_date
                     FROM Rentals r
                     JOIN Movies m ON r.movie_id = m.movie_id
                     JOIN Members mem ON r.member_id = mem.member_id
                     WHERE m.status = 0";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                Guid movieGuid = Guid.Parse(reader.GetString(reader.GetOrdinal("movie_guid")));
                Guid memberGuid = Guid.Parse(reader.GetString(reader.GetOrdinal("member_guid")));
                string movieName = reader.GetString(reader.GetOrdinal("movie_name"));
                string memberName = reader.GetString(reader.GetOrdinal("member_name"));
                DateTime rentalDate = reader.GetDateTime(reader.GetOrdinal("rental_date"));
                DateTime returnDueDate = reader.GetDateTime(reader.GetOrdinal("return_due_date"));

                result.Add(new Rental(Guid.NewGuid(), movieGuid, memberGuid, rentalDate, returnDueDate)
                {
                    MovieName = movieName,
                    MemberName = memberName
                });
            }

            connection.Close();

            return result;
        }

        public List<Rental> GetMemberRentals(Guid memberGuid)
        {
            List<Rental> result = new List<Rental>();
            string query = @"SELECT r.rental_id, m.guid AS movie_guid, mem.guid AS member_guid,
                     m.name AS movie_name, mem.name + ' ' + mem.surname AS member_name,
                     r.rental_date, r.return_due_date
                     FROM Rentals r
                     JOIN Movies m ON r.movie_id = m.movie_id
                     JOIN Members mem ON r.member_id = mem.member_id
                     WHERE mem.guid = @MemberGuid AND m.status = 0";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@MemberGuid", memberGuid.ToString());

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                Guid movieGuid = Guid.Parse(reader.GetString(reader.GetOrdinal("movie_guid")));
                Guid memGuid = Guid.Parse(reader.GetString(reader.GetOrdinal("member_guid")));
                string movieName = reader.GetString(reader.GetOrdinal("movie_name"));
                string memberName = reader.GetString(reader.GetOrdinal("member_name"));
                DateTime rentalDate = reader.GetDateTime(reader.GetOrdinal("rental_date"));
                DateTime returnDueDate = reader.GetDateTime(reader.GetOrdinal("return_due_date"));

                result.Add(new Rental(Guid.NewGuid(), movieGuid, memGuid, rentalDate, returnDueDate)
                {
                    MovieName = movieName,
                    MemberName = memberName
                });
            }
            connection.Close();

            return result;
        }

        public Rental ReturnMovie(Guid movieGuid)
        {
            string query = @"UPDATE Movies SET status = 1 WHERE guid = @MovieGuid;
                     DELETE FROM Rentals 
                     WHERE movie_id = (SELECT movie_id FROM Movies WHERE guid = @MovieGuid);";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@MovieGuid", movieGuid.ToString());
            connection.Open();
            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0 ? new Rental(Guid.NewGuid(), movieGuid, Guid.Empty, DateTime.MinValue, DateTime.MinValue) : null;
        }

    }
}

