using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace UserValidationApp
{
    public partial class UserInputControl : UserControl
    {
        public event Action<User> OnUserValidated;

        public UserInputControl()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                User user = new User
                {
                    FirstName = txtFirstName.Text.Trim(),
                    LastName = txtLastName.Text.Trim(),
                    Age = (int)numAge.Value,
                    Email = txtEmail.Text.Trim()
                };

                OnUserValidated?.Invoke(user);
            }
        }

        private bool ValidateForm()
        {
            bool isValid = true;
            errorProvider1.Clear();

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                errorProvider1.SetError(txtFirstName, "Введите имя");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                errorProvider1.SetError(txtLastName, "Введите фамилию");
                isValid = false;
            }

            if (numAge.Value < 1 || numAge.Value > 120)
            {
                errorProvider1.SetError(numAge, "Возраст от 1 до 120");
                isValid = false;
            }

            if (!Regex.IsMatch(txtEmail.Text,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errorProvider1.SetError(txtEmail, "Некорректный Email");
                isValid = false;
            }

            return isValid;
        }

    }
}

