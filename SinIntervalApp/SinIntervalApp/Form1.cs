using System;
using System.Windows.Forms;

namespace SinIntervalApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnInterval_Click(object sender, EventArgs e)
        {
            FormRange formRange = new FormRange();

            if (formRange.ShowDialog() == DialogResult.OK)
            {
                double left = formRange.LeftBorder;
                double right = formRange.RightBorder;

                lblInfo.Text = $"Левая граница: {left}, правая граница: {right}";

                CalculateSin(left, right);
            }
        }

        private void CalculateSin(double left, double right)
        {
            richTextBox1.Clear();

            double step = 0.1;

            for (double x = left; x <= right; x += step)
            {
                double y = Math.Sin(x);
                richTextBox1.AppendText(
                    $"x = {x:F1};   sin(x) ={y:F2}\n");
            }
        }
    }
}