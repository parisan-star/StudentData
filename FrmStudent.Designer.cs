namespace Data
{
    partial class FrmStudent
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
            Label lblCode;
            lblName = new Label();
            txtName = new TextBox();
            lblLastName = new Label();
            TxtStudenCode = new TextBox();
            txtLastName = new TextBox();
            Save = new Button();
            lblCode = new Label();
            SuspendLayout();
            // 
            // lblCode
            // 
            lblCode.AutoSize = true;
            lblCode.Location = new Point(120, 149);
            lblCode.Name = "lblCode";
            lblCode.Size = new Size(95, 20);
            lblCode.TabIndex = 4;
            lblCode.Text = "StudentCode";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(157, 53);
            lblName.Name = "lblName";
            lblName.Size = new Size(46, 20);
            lblName.TabIndex = 2;
            lblName.Text = "name";
            // 
            // txtName
            // 
            txtName.Location = new Point(227, 53);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 1;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(146, 98);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(69, 20);
            lblLastName.TabIndex = 5;
            lblLastName.Text = "lastname";
            // 
            // TxtStudenCode
            // 
            TxtStudenCode.Location = new Point(227, 142);
            TxtStudenCode.Name = "TxtStudenCode";
            TxtStudenCode.Size = new Size(125, 27);
            TxtStudenCode.TabIndex = 6;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(227, 98);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(125, 27);
            txtLastName.TabIndex = 7;
            // 
            // Save
            // 
            Save.Location = new Point(196, 239);
            Save.Name = "Save";
            Save.Size = new Size(94, 29);
            Save.TabIndex = 8;
            Save.Text = "btnSave";
            Save.UseVisualStyleBackColor = true;
            Save.Click += Save_Click;
            // 
            // FrmStudent
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(439, 379);
            Controls.Add(Save);
            Controls.Add(txtLastName);
            Controls.Add(TxtStudenCode);
            Controls.Add(lblLastName);
            Controls.Add(lblCode);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Name = "FrmStudent";
            Text = "v";
            Load += FrmStudent_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox txtName;
        private Label lblLastName;
        private TextBox TxtStudenCode;
        private TextBox txtLastName;
        private Button Save;
    }
}