using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HomeAffairsID
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            PopulateCitizenshipOptions();
        }

        private void PopulateCitizenshipOptions()
        {
            // Add citizenship options to the ListBox
            listBox1.Items.AddRange(new string[]
            {
                "South African", "Citizen", "Permanent Resident", "Visitor"
            });
        }

        // ── VALIDATE ID BUTTON ─────────────────────────────────────
        private void button1_Click(object sender, EventArgs e)
        {
            // Guard: check that inputs are not empty
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                listBox1.SelectedItem == null)
            {
                MessageBox.Show("Please fill in all fields.", "Missing Input",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Create a CitizenProfile — this also calculates age automatically
            CitizenProfile profile = new CitizenProfile(
                textBox1.Text.Trim(),
                textBox3.Text.Trim(),
                listBox1.SelectedItem.ToString()
            );

            // Show the validation result in textBox4 (age validation)
            textBox4.Text = profile.ValidateID();
        }

        // ── GENERATE PROFILE BUTTON ───────────────────────────────
        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                listBox1.SelectedItem == null)
            {
                MessageBox.Show("Please fill in all fields first.", "Missing Input",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CitizenProfile profile = new CitizenProfile(
                textBox1.Text.Trim(),
                textBox3.Text.Trim(),
                listBox1.SelectedItem.ToString()
            );

            // Build the formatted profile summary string
            string summary =
                "==== DIGITAL CITIZEN SUMMARY ====" + Environment.NewLine +
                $"Name: {profile.FullName}" + Environment.NewLine +
                $"ID Number: {profile.IDNumber}" + Environment.NewLine +
                $"Age: {profile.Age}" + Environment.NewLine +
                $"Citizenship: {profile.CitizenshipStatus}" + Environment.NewLine +
                $"Validation: {profile.ValidateID()}" + Environment.NewLine +
                $"Processed at: Home Affairs Digital Desk" + Environment.NewLine +
                $"Timestamp: {DateTime.Now:yyyy/MM/dd HH:mm:ss}";

            textBox2.Text = summary;
        }
    }
}
