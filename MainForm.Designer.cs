namespace School.Cafeteria
{
    partial class MainForm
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
            this.buttonPersonal = new System.Windows.Forms.Button();
            this.buttonDoc = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonPersonal
            // 
            this.buttonPersonal.Location = new System.Drawing.Point(384, 152);
            this.buttonPersonal.Name = "buttonPersonal";
            this.buttonPersonal.Size = new System.Drawing.Size(75, 23);
            this.buttonPersonal.TabIndex = 0;
            this.buttonPersonal.Text = "button1";
            this.buttonPersonal.UseVisualStyleBackColor = true;
            // 
            // buttonDoc
            // 
            this.buttonDoc.Location = new System.Drawing.Point(371, 263);
            this.buttonDoc.Name = "buttonDoc";
            this.buttonDoc.Size = new System.Drawing.Size(75, 23);
            this.buttonDoc.TabIndex = 1;
            this.buttonDoc.Text = "button1";
            this.buttonDoc.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonDoc);
            this.Controls.Add(this.buttonPersonal);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonPersonal;
        private System.Windows.Forms.Button buttonDoc;
    }
}