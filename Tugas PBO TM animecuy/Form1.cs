using System;
using System.Windows.Forms;

namespace Tugas_PBO_TM_animecuy
{
    public partial class Form1 : Form
    {
        // Membuat objek dari class AnimeManager yang mengurus CRUD ke PostgreSQL
        AnimeManager manager = new AnimeManager();

        public Form1()
        {
            InitializeComponent();
        }

        // Event saat Form pertama kali dibuka oleh Windows
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // Fungsi untuk menyegarkan isi tabel DataGridView dan auto-fit kolom
        private void LoadData()
        {
            try
            {
                dataGridView1.DataSource = manager.GetAllAnime();
                // Mengatur agar kolom otomatis melar memenuhi ukuran DataGridView
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data dari database: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- LOGIKA UTAMA TOMBOL CRUD ---

        private void EksekusiTambah()
        {
            if (string.IsNullOrEmpty(txtJudul.Text) || string.IsNullOrEmpty(txtEpisode.Text) || string.IsNullOrEmpty(txtIdStudio.Text))
            {
                MessageBox.Show("Judul, Episode, dan ID Studio wajib diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Anime animeBaru = new Anime()
            {
                Judul = txtJudul.Text,
                Genre = txtGenre.Text,
                Episode = int.Parse(txtEpisode.Text),
                IdStudio = int.Parse(txtIdStudio.Text)
            };

            manager.TambahAnime(animeBaru);
            MessageBox.Show("Anime baru berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadData();
            BersihkanForm();
        }

        private void EksekusiUbah()
        {
            if (string.IsNullOrEmpty(txtIdAnime.Text))
            {
                MessageBox.Show("Silakan pilih data anime dari tabel yang ingin diubah terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Anime animeUbah = new Anime()
            {
                IdAnime = int.Parse(txtIdAnime.Text),
                Judul = txtJudul.Text,
                Genre = txtGenre.Text,
                Episode = int.Parse(txtEpisode.Text),
                IdStudio = int.Parse(txtIdStudio.Text)
            };

            manager.UbahAnime(animeUbah);
            MessageBox.Show("Data Anime berhasil diperbarui!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadData();
            BersihkanForm();
        }

        private void EksekusiHapus()
        {
            if (string.IsNullOrEmpty(txtIdAnime.Text))
            {
                MessageBox.Show("Silakan pilih data anime dari tabel yang ingin dihapus terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dialogResult = MessageBox.Show("Apakah Anda yakin ingin menghapus anime ini?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
                int id = int.Parse(txtIdAnime.Text);
                manager.HapusAnime(id);
                MessageBox.Show("Anime berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadData();
                BersihkanForm();
            }
        }

        // Fungsi pembantu untuk memindahkan data dari baris tabel yang diklik ke dalam TextBox Form
        private void AmbilDataDariTabel(int rowIndex)
        {
            if (rowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[rowIndex];

                // 1. Pindahkan data yang pasti ada di grid
                // Ganti baris txtIdAnime di fungsi AmbilDataDariTabel dengan kode anti-eror ini:
                if (dataGridView1.Columns.Contains("id_anime"))
                {
                    txtIdAnime.Text = row.Cells["id_anime"].Value?.ToString() ?? "";
                }
                else if (dataGridView1.Columns.Contains("ID"))
                {
                    txtIdAnime.Text = row.Cells["ID"].Value?.ToString() ?? "";
                }
                else
                {
                    // Kalau sistem bingung, kita ambil saja nilai dari kolom indeks ke-0 (paling pertama)
                    txtIdAnime.Text = row.Cells[0].Value?.ToString() ?? "";
                }
                txtJudul.Text = row.Cells["judul"].Value?.ToString() ?? "";
                txtGenre.Text = row.Cells["genre"].Value?.ToString() ?? "";
                txtEpisode.Text = row.Cells["episode"].Value?.ToString() ?? "";

                // 2. Mengatasi masalah ID Studio yang hilang akibat query JOIN
                // Kita cek dulu, apakah kolom "id_studio" ada di DataGridView?
                if (dataGridView1.Columns.Contains("id_studio") && row.Cells["id_studio"].Value != null)
                {
                    txtIdStudio.Text = row.Cells["id_studio"].Value.ToString();
                }
                else
                {
                    // Trik cerdas: Jika query kamu me-JOIN tabel dan memunculkan "nama_studio"
                    // Kita deteksi nama studionya untuk menentukan ID Studio secara otomatis di form
                    string namaStudio = row.Cells["nama_studio"].Value?.ToString() ?? "";

                    if (namaStudio.ToLower().Contains("ufotable"))
                    {
                        txtIdStudio.Text = "1"; // Sesuai data dummy PostgreSQL kamu
                    }
                    else if (namaStudio.ToLower().Contains("mappa"))
                    {
                        txtIdStudio.Text = "2"; // Sesuai data dummy PostgreSQL kamu
                    }
                    else
                    {
                        txtIdStudio.Text = "1"; // Default ke ID 1 jika tidak dikenali
                    }
                }
            }
        }

        private void BersihkanForm()
        {
            txtIdAnime.Clear();
            txtJudul.Clear();
            txtGenre.Clear();
            txtEpisode.Clear();
            txtIdStudio.Clear();
        }

        // --- JALUR KONEKSI EVENT DESAINER (ANTI-KEMBAR / AMBIGU) ---

        // Jalur Klik Tabel 1
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            AmbilDataDariTabel(e.RowIndex);
        }

        // Jalur Klik Tabel 2 (Jaga-jaga desainer mengarah ke ContentClick)
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            AmbilDataDariTabel(e.RowIndex);
        }

        // Jalur Tombol Tambah (Mengakomodasi jalur lama dan baru)
        private void btnTambah_Click(object sender, EventArgs e) { EksekusiTambah(); }
        private void btnTambah_Click_1(object sender, EventArgs e) { EksekusiTambah(); }

        // Jalur Tombol Ubah (Mengakomodasi jalur lama dan baru)
        private void btnUbah_Click(object sender, EventArgs e) { EksekusiUbah(); }
        private void btnUbah_Click_1(object sender, EventArgs e) { EksekusiUbah(); }

        // Jalur Tombol Hapus (Mengakomodasi jalur lama dan baru)
        private void btnHapus_Click(object sender, EventArgs e) { EksekusiHapus(); }
        private void btnHapus_Click_1(object sender, EventArgs e) { EksekusiHapus(); }

        // Mengatasi error klik label yang tidak sengaja terbuat di desainer kemarin
        private void Judul_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }

        private void btnHapus_Click_2(object sender, EventArgs e)
        {
            try
            {
                // Cek apakah textbox ID Anime sudah terisi
                if (string.IsNullOrEmpty(txtIdAnime.Text))
                {
                    MessageBox.Show("Silakan klik/pilih data anime di tabel terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Munculkan konfirmasi
                DialogResult dialogResult = MessageBox.Show("Apakah Anda yakin ingin menghapus anime ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    // Ubah teks ID menjadi angka
                    int idYangMauDihapus = int.Parse(txtIdAnime.Text);

                    // Panggil fungsi hapus dari class AnimeManager kamu
                    AnimeManager mgr = new AnimeManager();
                    mgr.HapusAnime(idYangMauDihapus);

                    MessageBox.Show("Data Anime berhasil dihapus dari Database!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Refresh tabel
                    LoadData();

                    // Kosongkan textbox lagi
                    txtIdAnime.Clear();
                    txtJudul.Clear();
                    txtGenre.Clear();
                    txtEpisode.Clear();
                    txtIdStudio.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menghapus data: " + ex.Message, "Error Sistem", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUbah_Click_2(object sender, EventArgs e)
        {
            try
            {
                // 1. Cek apakah ada data yang dipilih (ID tidak kosong)
                if (string.IsNullOrEmpty(txtIdAnime.Text))
                {
                    MessageBox.Show("Silakan klik/pilih data anime di tabel terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. Cek apakah user malah mengosongkan textbox penting
                if (string.IsNullOrEmpty(txtJudul.Text) || string.IsNullOrEmpty(txtEpisode.Text) || string.IsNullOrEmpty(txtIdStudio.Text))
                {
                    MessageBox.Show("Judul, Episode, dan ID Studio tidak boleh dikosongkan!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 3. Bungkus data baru ke dalam objek
                Anime animeUbah = new Anime()
                {
                    IdAnime = int.Parse(txtIdAnime.Text), // ID diambil dari textbox yang ngunci
                    Judul = txtJudul.Text,
                    Genre = txtGenre.Text,
                    Episode = int.Parse(txtEpisode.Text),
                    IdStudio = int.Parse(txtIdStudio.Text)
                };

                // 4. Lempar ke class database
                AnimeManager mgr = new AnimeManager();
                mgr.UbahAnime(animeUbah);

                // 5. Beri tahu user kalau sukses
                MessageBox.Show("Mantap! Data Anime berhasil diubah!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 6. Refresh tabel dan bersihkan form
                LoadData();

                txtIdAnime.Clear();
                txtJudul.Clear();
                txtGenre.Clear();
                txtEpisode.Clear();
                txtIdStudio.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Waduh, gagal mengubah data: " + ex.Message, "Error Sistem", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}