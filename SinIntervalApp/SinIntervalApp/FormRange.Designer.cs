namespace SinIntervalApp
{
    partial class FormRange
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtLeft = new TextBox();
            txtRight = new TextBox();
            btnOk = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(116, 15);
            label1.TabIndex = 0;
            label1.Text = "Границы интервала";
            // 
            // txtLeft
            // 
            txtLeft.Location = new Point(10, 36);
            txtLeft.Name = "txtLeft";
            txtLeft.Size = new Size(100, 23);
            txtLeft.TabIndex = 1;
            // 
            // txtRight
            // 
            txtRight.Location = new Point(131, 36);
            txtRight.Name = "txtRight";
            txtRight.Size = new Size(100, 23);
            txtRight.TabIndex = 2;
            // 
            // btnOk
            // 
            btnOk.Location = new Point(10, 78);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(116, 23);
            btnOk.TabIndex = 3;
            btnOk.Text = "Передать данные";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(132, 78);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(147, 23);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Отменить передачу";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // FormRange
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(311, 129);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(txtRight);
            Controls.Add(txtLeft);
            Controls.Add(label1);
            Name = "FormRange";
            Text = "FormRange";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtLeft;
        private TextBox txtRight;
        private Button btnOk;
        private Button btnCancel;
    }
}