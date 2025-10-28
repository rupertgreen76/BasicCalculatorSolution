using CalculatorPrivateAssembly1;
using System;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace BasicCalculator
{
    public partial class FrmBasicCalculator : Form
    {
        public FrmBasicCalculator()
        {
            InitializeComponent();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            if (!float.TryParse(txtNumber1.Text, out float num1) ||
                !float.TryParse(txtNumber2.Text, out float num2))
            {
                MessageBox.Show("Please enter valid numbers.");
                return;
            }

            if (cmbOperation.SelectedItem == null)
            {
                MessageBox.Show("Please select an operation.");
                return;
            }

            string op = cmbOperation.SelectedItem.ToString();
            float result = 0;

            try
            {
                switch (op)
                {
                    case "+":
                        result = BasicComputation.Add(num1, num2);
                        break;
                    case "-":
                        result = BasicComputation.Subtract(num1, num2);
                        break;
                    case "*":
                        result = BasicComputation.Multiply(num1, num2);
                        break;
                    case "/":
                        result = BasicComputation.Divide(num1, num2);
                        break;
                }

                // Update the label text directly
                lblResult.Text = "Total: " + result.ToString("0.######");
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
