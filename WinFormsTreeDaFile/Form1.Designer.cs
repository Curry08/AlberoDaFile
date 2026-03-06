namespace WinFormsTreeDaFile
{
    partial class frmMain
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
            treeFile = new TreeView();
            lblFile = new Label();
            txtFile = new TextBox();
            btnLeggi = new Button();
            SuspendLayout();
            // 
            // treeFile
            // 
            treeFile.Location = new Point(12, 41);
            treeFile.Name = "treeFile";
            treeFile.Size = new Size(596, 215);
            treeFile.TabIndex = 0;
            // 
            // lblFile
            // 
            lblFile.AutoSize = true;
            lblFile.Location = new Point(12, 15);
            lblFile.Name = "lblFile";
            lblFile.Size = new Size(25, 15);
            lblFile.TabIndex = 1;
            lblFile.Text = "File";
            // 
            // txtFile
            // 
            txtFile.Location = new Point(43, 12);
            txtFile.Name = "txtFile";
            txtFile.Size = new Size(332, 23);
            txtFile.TabIndex = 2;
            // 
            // btnLeggi
            // 
            btnLeggi.Location = new Point(533, 12);
            btnLeggi.Name = "btnLeggi";
            btnLeggi.Size = new Size(75, 24);
            btnLeggi.TabIndex = 3;
            btnLeggi.Text = "Leggi";
            btnLeggi.UseVisualStyleBackColor = true;
            btnLeggi.Click += btnLeggi_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(620, 268);
            Controls.Add(btnLeggi);
            Controls.Add(txtFile);
            Controls.Add(lblFile);
            Controls.Add(treeFile);
            Name = "frmMain";
            Text = "Leggi File";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TreeView treeFile;
        private Label lblFile;
        private TextBox txtFile;
        private Button btnLeggi;
    }
}
