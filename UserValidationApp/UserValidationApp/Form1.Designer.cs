namespace UserValidationApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            userInputControl1 = new UserInputControl();
            txtUserInfo = new TextBox();
            SuspendLayout();
            // 
            // userInputControl1
            // 
            userInputControl1.Location = new Point(12, 23);
            userInputControl1.Name = "userInputControl1";
            userInputControl1.Size = new Size(267, 246);
            userInputControl1.TabIndex = 0;
            // 
            // txtUserInfo
            // 
            txtUserInfo.Location = new Point(372, 23);
            txtUserInfo.Multiline = true;
            txtUserInfo.Name = "txtUserInfo";
            txtUserInfo.ReadOnly = true;
            txtUserInfo.Size = new Size(191, 126);
            txtUserInfo.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtUserInfo);
            Controls.Add(userInputControl1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private UserInputControl userInputControl1;
        private TextBox txtUserInfo;
    }
}
