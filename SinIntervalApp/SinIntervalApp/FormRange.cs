using System;
using System.Globalization;
using System.Windows.Forms;

namespace SinIntervalApp
{
    public partial class FormRange : Form
    {
        public double LeftBorder { get; private set; }
        public double RightBorder { get; private set; }

        public FormRange()
        {
            InitializeComponent();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (TryParseDouble(txtLeft.Text, out double left) &&
                TryParseDouble(txtRight.Text, out double right))
            {
                if (left < right)
                {
                    LeftBorder = left;
                    RightBorder = right;
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Левая граница должна быть меньше правой");
                }
            }
            else
            {
                MessageBox.Show("Введите корректные числовые значения");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        //  3.14 и 3,14
        private bool TryParseDouble(string input, out double result)
        {
            input = input.Replace(',', '.');

            return double.TryParse(input,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out result);
        }
    }
}