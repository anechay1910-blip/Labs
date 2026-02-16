namespace SinIntervalApp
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
            label1 = new Label();
            lblInfo = new Label();
            richTextBox1 = new RichTextBox();
            btnInterval = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 18);
            label1.Name = "label1";
            label1.Size = new Size(223, 15);
            label1.TabIndex = 0;
            label1.Text = "Значение функции sin(x) на интервале:";
            // 
            // lblInfo
            // 
            lblInfo.AutoSize = true;
            lblInfo.Location = new Point(12, 45);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(38, 15);
            lblInfo.TabIndex = 1;
            lblInfo.Text = "label2";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(12, 93);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(223, 272);
            richTextBox1.TabIndex = 2;
            richTextBox1.Text = "";
            // 
            // btnInterval
            // 
            btnInterval.Location = new Point(252, 93);
            btnInterval.Name = "btnInterval";
            btnInterval.Size = new Size(75, 46);
            btnInterval.TabIndex = 3;
            btnInterval.Text = "Задать интервал";
            btnInterval.UseVisualStyleBackColor = true;
            btnInterval.Click += btnInterval_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(346, 392);
            Controls.Add(btnInterval);
            Controls.Add(richTextBox1);
            Controls.Add(lblInfo);
            Controls.Add(label1);
            Name = "Form1";
            Text = "sin(x)";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblInfo;
        private RichTextBox richTextBox1;
        private Button btnInterval;
    }
}
