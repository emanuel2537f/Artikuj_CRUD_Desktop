using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using System.Configuration;


namespace Artikul
{
    public partial class Form1 : Form
    {

        private int selectedId = - 1;


        public Form1()

        {
        InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DGV.CellClick += DGV_CellClick;


            ShfaqArtikujt();
            DGV.RowTemplate.Height = 40;


            cmbTipi.DropDownStyle = ComboBoxStyle.DropDownList;

            txtCmim.KeyPress += txtCmim_KeyPress;

            ShfaqArtikujt();


        }
        //buttona per test pa funksion
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conn"].ConnectionString))
                {
                    //string lloj = rbtnImportuar2.Checked ? "I" : "V";
                    //int kaTVSH = KaTVSH.Checked ? 1 : 0;

                    SqlCommand cmd = new SqlCommand(@"INSERT INTO [Table] 
                (Emertimi, Njesia, DataSkadences, Cmimi, Lloj, KaTVSH, Tipi, Barkod)
                VALUES (@e, @n, @d, @c, @l, @t, @ti, @b)", con);

                    cmd.Parameters.AddWithValue("@e", txtEmertim.Text);
                    cmd.Parameters.AddWithValue("@n", txtNjesi.Text);
                    cmd.Parameters.AddWithValue("@d", dtpData.Value);
                    cmd.Parameters.AddWithValue("@c", decimal.Parse(txtCmim.Text));
                    //cmd.Parameters.AddWithValue("@l", lloj);
                    //cmd.Parameters.AddWithValue("@t", kaTVSH);
                    cmd.Parameters.AddWithValue("@ti", cmbTipi.SelectedItem?.ToString() ?? "");
                    cmd.Parameters.AddWithValue("@b", txtBarkod.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }
        //DGV
        private void ShfaqArtikujt()
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conn"].ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM [Table]", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                DataTable dtDisplay = dt.Clone();

                dtDisplay.Columns["KaTVSH"].DataType = typeof(string);

                foreach (DataRow row in dt.Rows)
                {
                    DataRow newRow = dtDisplay.NewRow();

                    newRow["Id"] = row["Id"];
                    newRow["Emertimi"] = row["Emertimi"];
                    newRow["Njesia"] = row["Njesia"];
                    newRow["DataSkadences"] = row["DataSkadences"];
                    newRow["Cmimi"] = row["Cmimi"];

                    string lloj = row["Lloj"].ToString();
                    newRow["Lloj"] = (lloj == "Importuar") ? "I" : "V";

                    bool kaTVSH = Convert.ToBoolean(row["KaTVSH"]);
                    newRow["KaTVSH"] = kaTVSH ? "1" : "0";

                    newRow["Tipi"] = row["Tipi"];
                    newRow["Barkod"] = row["Barkod"];

                    dtDisplay.Rows.Add(newRow);
                }

                DGV.DataSource = dtDisplay;
            }

        }
        // button i searchit gunna desing
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conn"].ConnectionString))
            {
                string query;

                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    query = "SELECT * FROM [Table]";
                }
                else
                {
                    query = "SELECT * FROM [Table] WHERE Emertimi LIKE @search";
                }

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                DGV.DataSource = dt;
            }
        }
        // button i exit
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "A je i sigurt qe te dalesh?",
                "Konfirmo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        // button i ruajtjes
        private void guna2Button2_Click(object sender, EventArgs e)

        {


            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conn"].ConnectionString))
                {
                    string lloj = rbtnImportuar2.Checked ? "I" : "V";
                    int kaTVSH = KaTVSH.Checked ? 1 : 0;

                    SqlCommand cmd = new SqlCommand(@"INSERT INTO [Table] 
                (Emertimi, Njesia, DataSkadences, Cmimi, Lloj, KaTVSH, Tipi, Barkod)
                VALUES (@e, @n, @d, @c, @l, @t, @ti, @b)", con);

                    cmd.Parameters.AddWithValue("@e", txtEmertim.Text);
                    cmd.Parameters.AddWithValue("@n", txtNjesi.Text);
                    cmd.Parameters.AddWithValue("@d", dtpData.Value);
                    cmd.Parameters.AddWithValue("@c", decimal.Parse(txtCmim.Text));
                    cmd.Parameters.AddWithValue("@l", lloj);
                    cmd.Parameters.AddWithValue("@t", kaTVSH);
                    cmd.Parameters.AddWithValue("@ti", cmbTipi.SelectedItem?.ToString() ?? "");
                    cmd.Parameters.AddWithValue("@b", txtBarkod.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }


                ShfaqArtikujt();


                txtEmertim.Clear();
                txtNjesi.Clear();
                txtCmim.Clear();
                txtBarkod.Clear();
                cmbTipi.SelectedIndex = - 1;
                KaTVSH.Checked = false;
                rbtnImportuar2.Checked = false;
                rbtnVendi1.Checked = false;

                MessageBox.Show("artikulli u ruajt ");
            }
            catch (Exception ex)
            {
                MessageBox.Show("error: " + ex.Message);
            }
        }
        // buttoon i fshirjes 
        private void guna2Button4_Click(object sender, EventArgs e)
        {
            if (selectedId <= 0)
            {
                MessageBox.Show("zgjidh artikullin per ta fshire");
                return;
            }

            var confirm = MessageBox.Show("A doni ta fshini artikullin", "konfirmo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conn"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM [Table] WHERE Id = @id", con);
                cmd.Parameters.AddWithValue("@id", selectedId);

                con.Open();
                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("u fshi");
                    ShfaqArtikujt();
                }
                else
                {
                    MessageBox.Show("nuk u gjet");
                }
            }
        }
        //button i X
        private void label11_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "A je i sigurt per te hequr programin",
                "Konfirmo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        //butoni i minii
        private void label10_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void KaTVSH_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            if (selectedId <= 0)
            {
                MessageBox.Show("zgjidh artikullin ne list per update");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conn"].ConnectionString))
                {
                    string lloj = rbtnImportuar2.Checked ? "I" : "V";
                    int kaTVSH = KaTVSH.Checked ? 1 : 0;

                    if (!decimal.TryParse(txtCmim.Text.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal parsedCmim))
                    {
                        //n
                    }

                    SqlCommand cmd = new SqlCommand(@"UPDATE [Table] SET 
                Emertimi = @e,
                Njesia = @n,
                DataSkadences = @d,
                Cmimi = @c,
                Lloj = @l,
                KaTVSH = @t,
                Tipi = @ti,
                Barkod = @b
                WHERE Id = @id", con);

                    cmd.Parameters.AddWithValue("@e", txtEmertim.Text);
                    cmd.Parameters.AddWithValue("@n", txtNjesi.Text);
                    cmd.Parameters.AddWithValue("@d", dtpData.Value);
                    cmd.Parameters.AddWithValue("@c", parsedCmim);
                    cmd.Parameters.AddWithValue("@l", lloj);
                    cmd.Parameters.AddWithValue("@t", kaTVSH);
                    cmd.Parameters.AddWithValue("@ti", cmbTipi.SelectedItem?.ToString() ?? "");
                    cmd.Parameters.AddWithValue("@b", txtBarkod.Text);
                    cmd.Parameters.AddWithValue("@id", selectedId);

                    con.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("updated successfully");
                        ShfaqArtikujt();
                    }
                    else
                    {
                        MessageBox.Show("nuk u gjet");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gabim: " + ex.Message);
            }
        }

        private void DGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void DGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = DGV.Rows[e.RowIndex];
            if (row == null) return;

            if (row.Cells["Id"].Value != null && int.TryParse(row.Cells["Id"].Value.ToString(), out int id))
                selectedId = id;
            else
                selectedId = -1;

            txtEmertim.Text = row.Cells["Emertimi"].Value?.ToString() ?? "";
            txtNjesi.Text = row.Cells["Njesia"].Value?.ToString() ?? "";
            if (DateTime.TryParse(row.Cells["DataSkadences"].Value?.ToString(), out DateTime dt))
                dtpData.Value = dt;
            txtCmim.Text = row.Cells["Cmimi"].Value?.ToString() ?? "";

            string llojVal = row.Cells["Lloj"].Value?.ToString() ?? "";
            if (llojVal == "I")
            {
                rbtnImportuar2.Checked = true;
                rbtnVendi1.Checked = false;
            }
            else
            {
                rbtnImportuar2.Checked = false;
                rbtnVendi1.Checked = true;
            }

            string kaTVSHStr = row.Cells["KaTVSH"].Value?.ToString() ?? "0";
            KaTVSH.Checked = kaTVSHStr == "1" || kaTVSHStr.Equals("true", StringComparison.OrdinalIgnoreCase);

            cmbTipi.SelectedItem = row.Cells["Tipi"].Value?.ToString();
            txtBarkod.Text = row.Cells["Barkod"].Value?.ToString() ?? "";
        }

        private void txtCmim_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCmim_KeyPress(object sender, KeyPressEventArgs e)
        {
            char decimalSeparator = '.';
            if (e.KeyChar == ',') e.KeyChar = '.';

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != decimalSeparator)
            {
                e.Handled = true;
            }

            if (e.KeyChar == decimalSeparator && (sender as TextBox).Text.IndexOf(decimalSeparator) > -1)
            {
                e.Handled = true;
            }
        }
    }
}
