using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CalculatorPrivateAssembly1;

namespace BasicCalculator
{
    public partial class FrmBasicCalculator : Form
    {
        public FrmBasicCalculator()
        {
            InitializeComponent();
        }

        private bool TryGetInputs(out float a, out float b)
        {
            a = 0; b = 0;
            bool okA = float.TryParse(txtNumber1.Text.Trim(), out a);
            bool okB = float.TryParse(txtNumber2.Text.Trim(), out b);
            if (!okA || !okB)
            {
                MessageBox.Show("Please enter valid numbers (float).", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryGetInputs(out float a, out float b)) return;
            float result = BasicComputation.Add(a, b);
            lblResult.Text = result.ToString();
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            if (!TryGetInputs(out float a, out float b)) return;
            float result = BasicComputation.Subtract(a, b);
            lblResult.Text = result.ToString();
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            if (!TryGetInputs(out float a, out float b)) return;
            float result = BasicComputation.Multiply(a, b);
            lblResult.Text = result.ToString();
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            if (!TryGetInputs(out float a, out float b)) return;
            try
            {
                float result = BasicComputation.Divide(a, b);
                lblResult.Text = result.ToString();
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show(ex.Message, "Math error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblResult.Text = "∞";
            }
        }
    }
}