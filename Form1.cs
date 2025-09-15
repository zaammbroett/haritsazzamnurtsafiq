namespace AplikasiAbsenSederhana
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textnama_TextChanged(object sender, EventArgs e)
        {

        }

        private void textkelas_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void rbhadir_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textnoabsen_TextChanged(object sender, EventArgs e)
        {

        }

        private void rbsakit_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            // Ambil data dari textbox
            string nama = textnama.Text;
            string kelas = textkelas.Text;
            string absen = textnoabsen.Text;

            // Tentukan keterangan dari radio button
            string keterangan = "";
            if (rbhadir.Checked)
            {
                keterangan = "Hadir";
            }
            else if (rbizin.Checked)
            {
                keterangan = "Izin";
            }
            else if (rbsakit.Checked)
            {
                keterangan = "Sakit";
            }

            // Tampilkan hasil ke dalam Label (misalnya lblOutput ada di dalam gblistabsen)
            gblistabsen.Text = $"Nama       : {nama}\n" +
                             $"Kelas      : {kelas}\n" +
                             $"No Absen   : {absen}\n" +
                             $"Keterangan : {keterangan}";
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            // Kosongkan semua input
            textnama.Text = "";
            textkelas.Text = "";
            textnoabsen.Text = "";

            // Reset radio button
            rbhadir.Checked = false;
            rbizin.Checked = false;
            rbsakit.Checked = false;

            // Hapus output
            gblistabsen.Text = "";
        }

        private void gblistabsen_Enter(object sender, EventArgs e)
        {

        }
    }
}
