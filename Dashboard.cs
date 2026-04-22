using Microsoft.Data.SqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hospital_Management_System2
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnAddnp_Click(object sender, EventArgs e)
        {
            lableindecator1.ForeColor = System.Drawing.Color.Red;
            lableindecator2.ForeColor = System.Drawing.Color.Black;
            lableindecator3.ForeColor = System.Drawing.Color.Black;
            lableindecator4.ForeColor = System.Drawing.Color.Black;

            panel1.Visible = true;
            panel2.Visible = false;
            panel3.Visible = false;




        }

        private void btnAdddi_Click(object sender, EventArgs e)
        {
            lableindecator2.ForeColor = System.Drawing.Color.Red;
            lableindecator1.ForeColor = System.Drawing.Color.Black;
            lableindecator3.ForeColor = System.Drawing.Color.Black;
            lableindecator4.ForeColor = System.Drawing.Color.Black;

            panel1.Visible = true;
            panel2.Visible = true;
            panel3.Visible = false;

        }
        private void addFullhp_Click(object sender, EventArgs e)
        {
            lableindecator3.ForeColor = System.Drawing.Color.Red;
            lableindecator2.ForeColor = System.Drawing.Color.Black;
            lableindecator1.ForeColor = System.Drawing.Color.Black;
            lableindecator4.ForeColor = System.Drawing.Color.Black;

            panel3.Visible = true;
            panel1.Visible = true;
            panel2.Visible = true;

            int patientId;
            if (!int.TryParse(txtPid.Text.Trim(), out patientId))
            {
                MessageBox.Show("Please enter a valid numeric Patient ID");
                return;
            }

            string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=hospital;Integrated Security=True;";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"
                SELECT 
                    AddPatient.pid, 
                    AddPatient.name, 
                    PatientMore.Symptoms, 
                    PatientMore.Diagnosis, 
                    PatientMore.Medicines, 
                    PatientMore.Ward, 
                    PatientMore.Ward_type
                FROM 
                    AddPatient
                INNER JOIN 
                    PatientMore ON AddPatient.pid = PatientMore.pid
                WHERE 
                    AddPatient.pid = @Pid";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Pid", patientId);

                        SqlDataAdapter DA = new SqlDataAdapter(cmd);
                        DataSet DS = new DataSet();
                        DA.Fill(DS);

                        MessageBox.Show($"Rows returned: {DS.Tables[0].Rows.Count}");

                        dataGridView1.DataSource = DS.Tables[0];
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }




        private void btnAddhi_Click(object sender, EventArgs e)
        {
            lableindecator4.ForeColor = System.Drawing.Color.Red;
            lableindecator2.ForeColor = System.Drawing.Color.Black;
            lableindecator3.ForeColor = System.Drawing.Color.Black;
            lableindecator1.ForeColor = System.Drawing.Color.Black;
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text;
                string address = txtAdress.Text;
                Int64 contact = Convert.ToInt64(txtContact.Text);
                int age = Convert.ToInt32(txtAge.Text);
                string gender = txtGender.Text;
                string blood = txtBlood.Text;
                string any = txtAny.Text;
                int pid = Convert.ToInt32(txtPid.Text);

                SqlConnection con = new SqlConnection();
                con.ConnectionString = "Data Source=DESKTOP-U7PSVPU\\SQLEXPRESS;Database=hospital;Integrated Security=True;TrustServerCertificate=True;";

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;


                cmd.CommandText = "INSERT INTO AddPatient (Name, FULL_Address, Contact, Age, Gender, Blood_Group, Major_Disease, pid) " +
                              "VALUES (@Name, @Address, @Contact, @Age, @Gender, @BloodGroup, @Disease, @Pid)";

                // Add parameters
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Address", address);
                cmd.Parameters.AddWithValue("@Contact", contact);
                cmd.Parameters.AddWithValue("@Age", age);
                cmd.Parameters.AddWithValue("@Gender", gender);
                cmd.Parameters.AddWithValue("@BloodGroup", blood);
                cmd.Parameters.AddWithValue("@Disease", any);
                cmd.Parameters.AddWithValue("@Pid", pid);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Patient record saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



            txtName.Clear();
            txtAdress.Clear();
            txtContact.Clear();
            txtAge.Clear();
            txtBlood.Clear();
            txtAny.Clear();
            txtPid.Clear();
            txtGender.ResetText();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                if (int.TryParse(textBox1.Text, out int Pid))
                {
                    using (SqlConnection con = new SqlConnection("data source=DESKTOP-U7PSVPU\\SQLEXPRESS;database=hospital;integrated security=True;Encrypt=True;TrustServerCertificate=True"))
                    {
                        SqlCommand cmd = new SqlCommand("SELECT * FROM AddPatient WHERE Pid = @Pid", con);
                        cmd.Parameters.AddWithValue("@Pid", Pid);

                        SqlDataAdapter DA = new SqlDataAdapter(cmd);
                        DataSet DS = new DataSet();
                        DA.Fill(DS);
                        dataGridView1.DataSource = DS.Tables[0];
                    }
                }
                else
                {
                    // Optionally clear the grid or show a message if not a valid int
                    dataGridView1.DataSource = null;
                }
            }
            else
            {
                // Optionally clear the grid if textbox is empty
                dataGridView1.DataSource = null;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int Pid = Convert.ToInt32(textBox1.Text);
                string sympt = txtSymptoms.Text;
                string diag = txtDiagnosis.Text;
                string medicine = txtMedicines.Text;
                string ward = txtWard.Text;
                string wardt = txtTward.Text;

                using (SqlConnection con = new SqlConnection("data source=DESKTOP-U7PSVPU\\SQLEXPRESS;database=hospital;integrated security=True;Encrypt=True;TrustServerCertificate=True"))
                {
                    con.Open();

                    // Step 1: Check if the patient exists in PatientMore
                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM PatientMore WHERE Pid = @Pid", con);
                    checkCmd.Parameters.AddWithValue("@Pid", Pid);

                    int count = (int)checkCmd.ExecuteScalar();

                    SqlCommand cmd;
                    if (count > 0)
                    {
                        // Step 2: Record exists, perform UPDATE
                        cmd = new SqlCommand(@"UPDATE PatientMore 
                                   SET Symptoms = @sympt, Diagnosis = @diag, Medicines = @med, Ward = @ward, Ward_type = @wardt 
                                   WHERE Pid = @Pid", con);
                    }
                    else
                    {
                        // Step 3: Record doesn't exist, perform INSERT
                        cmd = new SqlCommand(@"INSERT INTO PatientMore 
                                   (Pid, Symptoms, Diagnosis, Medicines, Ward, Ward_type) 
                                   VALUES (@Pid, @sympt, @diag, @med, @ward, @wardt)", con);
                    }

                    // Add parameters for both cases
                    cmd.Parameters.AddWithValue("@Pid", Pid);
                    cmd.Parameters.AddWithValue("@sympt", sympt);
                    cmd.Parameters.AddWithValue("@diag", diag);
                    cmd.Parameters.AddWithValue("@med", medicine);
                    cmd.Parameters.AddWithValue("@ward", ward);
                    cmd.Parameters.AddWithValue("@wardt", wardt);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Diagnosis details saved successfully.");
                    }
                    else
                    {
                        MessageBox.Show("No changes were made.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void txtSymptoms_TextChanged(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label17_Click_1(object sender, EventArgs e)
        {

        }
    }
}
