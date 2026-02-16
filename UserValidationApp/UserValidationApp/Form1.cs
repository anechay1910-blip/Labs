namespace UserValidationApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            userInputControl1.OnUserValidated += UserReceived;
        }

        private void UserReceived(User user)
        {
            txtUserInfo.Text = user.ToString();
        }
    }
}
