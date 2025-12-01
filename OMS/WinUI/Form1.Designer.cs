namespace WinUI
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
            txtDName = new TextBox();
            txtDesc = new TextBox();
            btnCreate = new Button();
            groupBox1 = new GroupBox();
            btnDelete = new Button();
            txtDid = new TextBox();
            lblSuccesmsg = new Label();
            button1 = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txtDName
            // 
            txtDName.Location = new Point(270, 86);
            txtDName.Name = "txtDName";
            txtDName.Size = new Size(238, 27);
            txtDName.TabIndex = 0;
            txtDName.Text = "Enter Department Name";
            // 
            // txtDesc
            // 
            txtDesc.Location = new Point(270, 164);
            txtDesc.Name = "txtDesc";
            txtDesc.ScrollBars = ScrollBars.Both;
            txtDesc.Size = new Size(238, 27);
            txtDesc.TabIndex = 1;
            txtDesc.Text = "Enter Description";
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(98, 158);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(119, 41);
            btnCreate.TabIndex = 2;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(btnCreate);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(txtDid);
            groupBox1.Controls.Add(lblSuccesmsg);
            groupBox1.Location = new Point(172, 53);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(492, 368);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Create Department";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(219, 265);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // txtDid
            // 
            txtDid.Location = new Point(47, 265);
            txtDid.Name = "txtDid";
            txtDid.Size = new Size(125, 27);
            txtDid.TabIndex = 1;
            txtDid.Text = "Enter Did";
            // 
            // lblSuccesmsg
            // 
            lblSuccesmsg.AutoSize = true;
            lblSuccesmsg.Location = new Point(96, 230);
            lblSuccesmsg.Name = "lblSuccesmsg";
            lblSuccesmsg.Size = new Size(0, 20);
            lblSuccesmsg.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(365, 271);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 3;
            button1.Text = "Get";
            button1.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtDesc);
            Controls.Add(txtDName);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtDName;
        private TextBox txtDesc;
        private Button btnCreate;
        private GroupBox groupBox1;
        private Label lblSuccesmsg;
        private Button btnDelete;
        private TextBox txtDid;
        private Button button1;
    }
}
