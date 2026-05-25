namespace Tugas_PBO_TM_animecuy
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            dataGridView1 = new DataGridView();
            txtIdAnime = new TextBox();
            txtJudul = new TextBox();
            txtGenre = new TextBox();
            txtEpisode = new TextBox();
            txtIdStudio = new TextBox();
            btnTambah = new Button();
            btnUbah = new Button();
            btnHapus = new Button();
            pictureBox1 = new PictureBox();
            Judul = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.FromArgb(22, 33, 62);
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(128, 128, 255);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(26, 26, 46);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(233, 69, 96);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(233, 69, 96);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(128, 128, 255);
            dataGridView1.Location = new Point(376, 34);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(376, 330);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // txtIdAnime
            // 
            txtIdAnime.BackColor = Color.Gray;
            txtIdAnime.Location = new Point(258, 55);
            txtIdAnime.Name = "txtIdAnime";
            txtIdAnime.Size = new Size(100, 23);
            txtIdAnime.TabIndex = 1;
            // 
            // txtJudul
            // 
            txtJudul.Location = new Point(258, 110);
            txtJudul.Name = "txtJudul";
            txtJudul.Size = new Size(100, 23);
            txtJudul.TabIndex = 2;
            // 
            // txtGenre
            // 
            txtGenre.Location = new Point(258, 169);
            txtGenre.Name = "txtGenre";
            txtGenre.Size = new Size(100, 23);
            txtGenre.TabIndex = 3;
            // 
            // txtEpisode
            // 
            txtEpisode.Location = new Point(258, 228);
            txtEpisode.Name = "txtEpisode";
            txtEpisode.Size = new Size(100, 23);
            txtEpisode.TabIndex = 4;
            // 
            // txtIdStudio
            // 
            txtIdStudio.Location = new Point(258, 286);
            txtIdStudio.Name = "txtIdStudio";
            txtIdStudio.Size = new Size(100, 23);
            txtIdStudio.TabIndex = 5;
            // 
            // btnTambah
            // 
            btnTambah.BackColor = Color.FromArgb(22, 33, 62);
            btnTambah.BackgroundImageLayout = ImageLayout.Stretch;
            btnTambah.FlatAppearance.BorderSize = 0;
            btnTambah.FlatStyle = FlatStyle.Flat;
            btnTambah.ForeColor = Color.White;
            btnTambah.Location = new Point(96, 370);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(75, 23);
            btnTambah.TabIndex = 6;
            btnTambah.Text = "Add";
            btnTambah.UseVisualStyleBackColor = false;
            btnTambah.Click += btnTambah_Click_1;
            // 
            // btnUbah
            // 
            btnUbah.BackColor = Color.FromArgb(22, 33, 62);
            btnUbah.FlatAppearance.BorderSize = 0;
            btnUbah.FlatStyle = FlatStyle.Flat;
            btnUbah.ForeColor = Color.White;
            btnUbah.Location = new Point(199, 370);
            btnUbah.Name = "btnUbah";
            btnUbah.Size = new Size(75, 23);
            btnUbah.TabIndex = 7;
            btnUbah.Text = "Edit";
            btnUbah.UseVisualStyleBackColor = false;
            btnUbah.Click += btnUbah_Click_2;
            // 
            // btnHapus
            // 
            btnHapus.BackColor = Color.FromArgb(22, 33, 62);
            btnHapus.FlatAppearance.BorderSize = 0;
            btnHapus.FlatStyle = FlatStyle.Flat;
            btnHapus.ForeColor = Color.White;
            btnHapus.Location = new Point(301, 370);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(75, 23);
            btnHapus.TabIndex = 8;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = false;
            btnHapus.Click += btnHapus_Click_2;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.Amor_gatuno_gótico;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(96, 34);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(280, 330);
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // Judul
            // 
            Judul.AutoSize = true;
            Judul.BackColor = Color.Transparent;
            Judul.FlatStyle = FlatStyle.Flat;
            Judul.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Judul.ForeColor = Color.White;
            Judul.Location = new Point(258, 92);
            Judul.Name = "Judul";
            Judul.Size = new Size(83, 15);
            Judul.TabIndex = 11;
            Judul.Text = "Judul Anime";
            Judul.Click += Judul_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(258, 151);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 12;
            label1.Text = "Genre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.FlatStyle = FlatStyle.Flat;
            label2.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(258, 210);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 13;
            label2.Text = "Episode";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Black;
            label3.FlatStyle = FlatStyle.Flat;
            label3.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(258, 268);
            label3.Name = "label3";
            label3.Size = new Size(76, 15);
            label3.TabIndex = 14;
            label3.Text = "Id Studio le";
            label3.Click += label3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            BackgroundImage = Properties.Resources.Leven_met_PPPD__patronen_maken_van_mij_een_zombie___Stichting_Hoormij;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Judul);
            Controls.Add(btnHapus);
            Controls.Add(btnUbah);
            Controls.Add(btnTambah);
            Controls.Add(txtIdStudio);
            Controls.Add(txtEpisode);
            Controls.Add(txtGenre);
            Controls.Add(txtJudul);
            Controls.Add(txtIdAnime);
            Controls.Add(dataGridView1);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private TextBox txtIdAnime;
        private TextBox txtJudul;
        private TextBox txtGenre;
        private TextBox txtEpisode;
        private TextBox txtIdStudio;
        private Button btnTambah;
        private Button btnUbah;
        private Button btnHapus;
        private PictureBox pictureBox1;
        private Label Judul;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
