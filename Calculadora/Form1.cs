using System;
using System.Globalization;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class Form1 : Form
    {
        private double currentValue = 0.0;
        private double memoryValue = 0.0;
        private string pendingOperator = null;
        private bool isNewEntry = true;
        private bool errorState = false;

        public Form1()
        {
            InitializeComponent();
            txtDisplay.Text = "0";
        }

        private double DisplayValue
        {
            get
            {
                if (double.TryParse(txtDisplay.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out double v))
                    return v;
                return 0.0;
            }
            set
            {
                if (double.IsNaN(value) || double.IsInfinity(value))
                {
                    ShowError();
                }
                else
                {
                    txtDisplay.Text = value.ToString("G15", CultureInfo.InvariantCulture);
                    isNewEntry = true;
                }
            }
        }

        private void ShowError(string msg = "Error")
        {
            txtDisplay.Text = msg;
            errorState = true;
            pendingOperator = null;
            isNewEntry = true;
        }

        private void ClearErrorIfNeeded()
        {
            if (errorState)
            {
                txtDisplay.Text = "0";
                errorState = false;
            }
        }

        private void BtnDigit_Click(object sender, EventArgs e)
        {
            ClearErrorIfNeeded();
            var b = (Button)sender;
            if (isNewEntry || txtDisplay.Text == "0")
            {
                txtDisplay.Text = b.Text;
                isNewEntry = false;
            }
            else
            {
                txtDisplay.Text += b.Text;
            }
        }

        private void BtnDecimal_Click(object sender, EventArgs e)
        {
            ClearErrorIfNeeded();
            if (isNewEntry)
            {
                txtDisplay.Text = "0.";
                isNewEntry = false;
            }
            else if (!txtDisplay.Text.Contains("."))
            {
                txtDisplay.Text += ".";
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            currentValue = 0.0;
            pendingOperator = null;
            isNewEntry = true;
            errorState = false;
            txtDisplay.Text = "0";
        }

        private void BtnClearEntry_Click(object sender, EventArgs e)
        {
            ClearErrorIfNeeded();
            txtDisplay.Text = "0";
            isNewEntry = true;
        }

        private void BtnBackspace_Click(object sender, EventArgs e)
        {
            ClearErrorIfNeeded();
            if (!isNewEntry && txtDisplay.Text.Length > 0)
            {
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
                if (txtDisplay.Text.Length == 0 || txtDisplay.Text == "-")
                {
                    txtDisplay.Text = "0";
                    isNewEntry = true;
                }
            }
        }

        private void BtnOperator_Click(object sender, EventArgs e)
        {
            ClearErrorIfNeeded();
            var b = (Button)sender;
            string op = b.Tag?.ToString() ?? b.Text;

            if (pendingOperator != null && !isNewEntry)
            {
                // Compute with previous operator
                double result;
                if (!TryApplyOperator(currentValue, DisplayValue, pendingOperator, out result))
                {
                    ShowError();
                    return;
                }
                currentValue = result;
                txtDisplay.Text = currentValue.ToString("G15", CultureInfo.InvariantCulture);
            }
            else
            {
                currentValue = DisplayValue;
            }

            pendingOperator = op;
            isNewEntry = true;
        }

        private void BtnEquals_Click(object sender, EventArgs e)
        {
            ClearErrorIfNeeded();
            if (pendingOperator != null)
            {
                double result;
                if (!TryApplyOperator(currentValue, DisplayValue, pendingOperator, out result))
                {
                    ShowError();
                    return;
                }
                DisplayValue = result;
                currentValue = result;
                pendingOperator = null;
                isNewEntry = true;
            }
        }

        private bool TryApplyOperator(double a, double b, string op, out double result)
        {
            result = 0.0;
            try
            {
                switch (op)
                {
                    case "+": result = a + b; break;
                    case "-": result = a - b; break;
                    case "×": 
                    case "*": result = a * b; break;
                    case "÷": 
                    case "/": 
                        if (b == 0.0) { ShowError("Div/0"); return false; }
                        result = a / b; break;
                    case "^": result = Math.Pow(a, b); break;
                    default: return false;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void BtnSqrt_Click(object sender, EventArgs e)
        {
            ClearErrorIfNeeded();
            double x = DisplayValue;
            if (x < 0) { ShowError("Inv √"); return; }
            DisplayValue = Math.Sqrt(x);
        }

        private void BtnPi_Click(object sender, EventArgs e)
        {
            ClearErrorIfNeeded();
            txtDisplay.Text = Math.PI.ToString(CultureInfo.InvariantCulture);
            isNewEntry = true;
        }

        private void BtnLog_Click(object sender, EventArgs e)
        {
            ClearErrorIfNeeded();
            double x = DisplayValue;
            if (x <= 0) { ShowError("Inv log"); return; }
            DisplayValue = Math.Log10(x);
        }

        private void BtnPercent_Click(object sender, EventArgs e)
        {
            ClearErrorIfNeeded();
            // Typical behavior: when there is a pending operator, compute b = a * (b / 100)
            if (pendingOperator != null)
            {
                double b = currentValue * (DisplayValue / 100.0);
                txtDisplay.Text = b.ToString("G15", System.Globalization.CultureInfo.InvariantCulture);
                isNewEntry = true;
            }
        }

        private void BtnReciprocal_Click(object sender, EventArgs e)
        {
            ClearErrorIfNeeded();
            double x = DisplayValue;
            if (x == 0.0) { ShowError("Div/0"); return; }
            DisplayValue = 1.0 / x;
        }

        private void BtnSquare_Click(object sender, EventArgs e)
        {
            ClearErrorIfNeeded();
            double x = DisplayValue;
            DisplayValue = x * x;
        }

        private void BtnNegate_Click(object sender, EventArgs e)
        {
            ClearErrorIfNeeded();
            double x = DisplayValue;
            DisplayValue = -x;
        }

        // Memory functions
        private void BtnMPlus_Click(object sender, EventArgs e)
        {
            ClearErrorIfNeeded();
            memoryValue += DisplayValue;
        }

        private void BtnMMinus_Click(object sender, EventArgs e)
        {
            ClearErrorIfNeeded();
            memoryValue -= DisplayValue;
        }

        private void BtnMC_Click(object sender, EventArgs e)
        {
            memoryValue = 0.0;
        }

        private void BtnMR_Click(object sender, EventArgs e)
        {
            ClearErrorIfNeeded();
            txtDisplay.Text = memoryValue.ToString("G15", CultureInfo.InvariantCulture);
            isNewEntry = true;
        }
    }
}
