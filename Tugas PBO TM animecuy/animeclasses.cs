using System;
using System.Data;
using Npgsql; // <--- WAJIB MENGGUNAKAN INI SEKARANG

namespace Tugas_PBO_TM_animecuy
{
    // CLASS 1: Menangani Koneksi Database PostgreSQL
    public class DatabaseCon
    {
        // Ganti PASSWORD_KAMU sesuai dengan password postgres saat install
        public string connString = "Host=localhost;Port=5432;Username=postgres;Password=2387;Database=anudataanime";

        public NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connString);
        }
    }

    // CLASS 2: Model Objek Anime (Encapsulation)
    public class Anime
    {
        public int IdAnime { get; set; }
        public string Judul { get; set; }
        public string Genre { get; set; }
        public int Episode { get; set; }
        public int IdStudio { get; set; }
    }

    // CLASS 3: Mengelola Logika CRUD
    public class AnimeManager
    {
        DatabaseCon db = new DatabaseCon();

        // READ
        public DataTable GetAllAnime()
        {
            DataTable dt = new DataTable();
            using (NpgsqlConnection conn = db.GetConnection())
            {
                // Query disesuaikan dengan huruf kecil PostgreSQL
                string query = @"SELECT a.id_anime, a.judul, a.genre, a.episode, s.nama_studio 
                                 FROM anime a JOIN studio s ON a.id_studio = s.id_studio";
                NpgsqlCommand cmd = new NpgsqlCommand(query, conn);
                NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd);
                adapter.Fill(dt);
            }
            return dt;
        }

        // CREATE
        public void TambahAnime(Anime anime)
        {
            using (NpgsqlConnection conn = db.GetConnection())
            {
                string query = "INSERT INTO anime (judul, genre, episode, id_studio) VALUES (@judul, @genre, @episode, @id_studio)";
                NpgsqlCommand cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@judul", anime.Judul);
                cmd.Parameters.AddWithValue("@genre", anime.Genre);
                cmd.Parameters.AddWithValue("@episode", anime.Episode);
                cmd.Parameters.AddWithValue("@id_studio", anime.IdStudio);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // UPDATE
        public void UbahAnime(Anime anime)
        {
            using (NpgsqlConnection conn = db.GetConnection())
            {
                string query = "UPDATE anime SET judul=@judul, genre=@genre, episode=@episode, id_studio=@id_studio WHERE id_anime=@id_anime";
                NpgsqlCommand cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@judul", anime.Judul);
                cmd.Parameters.AddWithValue("@genre", anime.Genre);
                cmd.Parameters.AddWithValue("@episode", anime.Episode);
                cmd.Parameters.AddWithValue("@id_studio", anime.IdStudio);
                cmd.Parameters.AddWithValue("@id_anime", anime.IdAnime);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // DELETE
        public void HapusAnime(int id)
        {
            using (NpgsqlConnection conn = db.GetConnection())
            {
                // Pastikan nama tabelnya "anime" dan kolom primari key-nya "id_anime"
                string query = "DELETE FROM anime WHERE id_anime = @id";

                NpgsqlCommand cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}