using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace BMICalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Ensure click handlers are wired in case Designer wired different names.
            btnCalculate.Click += BtnCalculate_Click;
            btnClear.Click += BtnClear_Click;
        }

        private void metroTextBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void InputChanged(object sender, EventArgs e)
        {

        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            CalculateAndDisplayBMI();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void CalculateAndDisplayBMI()
        {
            // Validation: gender
            if (!(radioMale.Checked || radioFemale.Checked))
            {
                MessageBox.Show("Please select a gender.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                radioMale.Focus();
                return;
            }

            // Validation: age
            if (!int.TryParse(txtAge.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out int age) || age <= 0)
            {
                MessageBox.Show("Please enter a valid age (positive integer).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAge.Focus();
                return;
            }

            // Validation: height (cm)
            if (!double.TryParse(txtHeight.Text.Trim(), NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out double heightCm) || heightCm <= 0)
            {
                MessageBox.Show("Please enter a valid height in centimeters (positive number).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHeight.Focus();
                return;
            }

            // Validation: weight (kg)
            if (!double.TryParse(txtWeight.Text.Trim(), NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out double weightKg) || weightKg <= 0)
            {
                MessageBox.Show("Please enter a valid weight in kilograms (positive number).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtWeight.Focus();
                return;
            }

            // Calculate BMI
            double heightM = heightCm / 100.0;
            double bmi = weightKg / (heightM * heightM);

            // Display BMI formatted to one decimal place
            txtBMI.Text = bmi.ToString("0.0", CultureInfo.CurrentCulture);

            // Determine category (use requested labels: underweight, normal weight, overweight, obese)
            string category;
            if (bmi < 18.5)
            {
                category = "underweight";
            }
            else if (bmi < 25.0)
            {
                category = "normal weight";
            }
            else if (bmi < 30.0)
            {
                category = "overweight";
            }
            else
            {
                category = "obese";
            }

            txtCategory.Text = category;

            try
            {
                string genderPrefix = radioMale.Checked ? "male" : "female";
                string imageFileName = $"{genderPrefix}_{category.Replace(" ", "")}.png";

                // Common places to look for images
                var candidates = new System.Collections.Generic.List<string>();
                string baseDir = AppDomain.CurrentDomain.BaseDirectory ?? Application.StartupPath;
                candidates.Add(Path.Combine(baseDir, "Images", imageFileName));                      // bin\Debug\Images\name.png
                candidates.Add(Path.Combine(baseDir, imageFileName));                               // bin\Debug\name.png
                candidates.Add(Path.GetFullPath(Path.Combine(baseDir, "..", "..", "Images", imageFileName))); // projectRoot\Images\name.png
                candidates.Add(Path.Combine(Application.StartupPath, "Images", imageFileName));      // Application.StartupPath fallback

                string foundPath = null;
                foreach (var p in candidates)
                {
                    if (File.Exists(p))
                    {
                        foundPath = p;
                        break;
                    }
                }

                if (foundPath != null)
                {
                    // Load image from disk
                    pictureBox1.Image = Image.FromFile(foundPath);
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    pictureBox1.Image = null;
                    string attempted = string.Join(Environment.NewLine, candidates);
                    MessageBox.Show($"Image not found: {imageFileName}\nSearched locations:{Environment.NewLine}{attempted}", "Image Missing", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtAge.Text = string.Empty;
            txtHeight.Text = string.Empty;
            txtWeight.Text = string.Empty;
            txtBMI.Text = string.Empty;
            txtCategory.Text = string.Empty;
            radioMale.Checked = false;
            radioFemale.Checked = false;

            txtAge.Focus();
            pictureBox1.Image = null;
        }

        private void txtBMI_TextChanged(object sender, EventArgs e)
        {

        }

        private void royalEllipseButton1_Click(object sender, EventArgs e)
        {

        }

        // Some Designer files wire to these names; delegate to the shared implementations.
        private void btnCalculate_Click_1(object sender, EventArgs e)
        {
            CalculateAndDisplayBMI();
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }

}