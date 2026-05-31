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

namespace Maloprodaja
{
    public partial class Form1 : Form
    {
        DataTable dtArtikli;
        DataTable dtPopust;
        bool ucitaj = false;
        public Form1()
        {
            InitializeComponent();
            groupBox1.Enabled = false;
            UcitajBazu();
        }

        public void UcitajBazu()
        {
            try
            {
                using(SqlConnection konekt = new SqlConnection(Konekcija.kon))
                {
                    konekt.Open();
                    SqlDataAdapter adapterArtikli = new SqlDataAdapter("SELECT ArtikalID,Naziv,Cena,Popust FROM Artikli", konekt);
                    dtArtikli = new DataTable();
                    adapterArtikli.Fill(dtArtikli);
                    SqlDataAdapter adapterPopust = new SqlDataAdapter("SELECT PopustID,Opis FROM Popusti", konekt);
                    dtPopust = new DataTable();
                    adapterPopust.Fill(dtPopust);

                    dataGridView1.Columns.Clear();
                    dataGridView1.AutoGenerateColumns = true;
                    dataGridView1.DataSource = dtArtikli;
                    dataGridView1.Columns["Popust"].Visible = false;

                    DataGridViewComboBoxColumn cb = new DataGridViewComboBoxColumn();
                    cb.HeaderText = "Popust";
                    cb.DataPropertyName = "Popust";
                    cb.ValueMember = "PopustID";
                    cb.DisplayMember = "Opis";
                    cb.DataSource = dtPopust;
                    dataGridView1.Columns.Add(cb);

                    SqlCommand komanda = new SqlCommand("SELECT COUNT(*) FROM Artikli WHERE Popust != 4", konekt);
                    tbUkArtPopust.Text = komanda.ExecuteScalar().ToString();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnOdobri_Click(object sender, EventArgs e)
        {
            DialogResult rez = MessageBox.Show("Da li zelite da sacuvate promene?","Pitanje?",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if(rez == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection konekt = new SqlConnection(Konekcija.kon))
                    {
                        konekt.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter("SELECT ArtikalID,Naziv,Cena,Popust FROM Artikli", konekt);
                        SqlCommandBuilder komanda = new SqlCommandBuilder(adapter);
                        adapter.Update(dtArtikli);
                    }
                    MessageBox.Show("Uspesno sacuvano!","Potvrda!",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    UcitajBazu();
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                UcitajBazu();
            }
        }

        private void brisiArtikleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Obelezite artikal za brisanje!", "Obavestenje!", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return;
            }
            DialogResult rez = MessageBox.Show("Da li zelite da obrisete artikal?", "Pitanje?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if( rez == DialogResult.Yes )
            {
                try
                {
                    int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ArtikalID"].Value);
                    using (SqlConnection konekt = new SqlConnection(Konekcija.kon))
                    {
                        konekt.Open();
                        SqlCommand komanda = new SqlCommand("DELETE FROM Artikli WHERE ArtikalID = @Artikal", konekt);
                        komanda.Parameters.AddWithValue("@Artikal", id);
                        komanda.ExecuteNonQuery();
                    }
                    MessageBox.Show("Uspesno Obrisano!", "Potvrda!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UcitajBazu();
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void pretragaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            groupBox1.Enabled = true;
            ucitaj = true;
            comboBox1.ValueMember = "PopustID";
            comboBox1.DisplayMember = "Opis";
            comboBox1.SelectedIndex = -1;
            comboBox1.DataSource = dtPopust;
            ucitaj = false;
        }

        public void PopustIzracunaj()
        {
            try
            {
                int id = Convert.ToInt32(comboBox1.SelectedValue);
                using (SqlConnection konekt = new SqlConnection(Konekcija.kon))
                {
                    konekt.Open();
                    SqlCommand komanda = new SqlCommand("SELECT count(*),MAX(Cena),AVG(Cena) FROM Artikli WHERE Popust = @P", konekt);
                    komanda.Parameters.AddWithValue("@P", id);
                    SqlDataReader citac = komanda.ExecuteReader();
                    if(citac.Read())
                    {
                        tbUkupno.Text = citac[0].ToString();
                        tbMax.Text = citac[1].ToString();
                        tbProsek.Text = citac[2].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void racunajToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection konekt = new SqlConnection(Konekcija.kon))
                {
                    konekt.Open();
                    SqlCommand komanda = new SqlCommand("SELECT Naziv FROM Artikli WHERE Popust != 4 ORDER BY Cena DESC", konekt);
                    SqlDataReader citac = komanda.ExecuteReader();
                    richTextBox1.Clear();
                    while (citac.Read())
                    {
                        richTextBox1.AppendText(citac["Naziv"].ToString() + Environment.NewLine);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(ucitaj)
                return;
            PopustIzracunaj();
        }
    }
}
