namespace Quiz_Game_Project
{
    partial class Form4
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
            this.components = new System.ComponentModel.Container();
            this.lblScreenTimer1 = new System.Windows.Forms.Label();
            this.countdownTimer1 = new System.Windows.Forms.Timer(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblScreenTimer1
            // 
            this.lblScreenTimer1.AutoSize = true;
            this.lblScreenTimer1.BackColor = System.Drawing.Color.Transparent;
            this.lblScreenTimer1.Font = new System.Drawing.Font("Arial Narrow", 120F, System.Drawing.FontStyle.Bold);
            this.lblScreenTimer1.ForeColor = System.Drawing.Color.White;
            this.lblScreenTimer1.Location = new System.Drawing.Point(115, 121);
            this.lblScreenTimer1.Name = "lblScreenTimer1";
            this.lblScreenTimer1.Size = new System.Drawing.Size(0, 183);
            this.lblScreenTimer1.TabIndex = 0;
            // 
            // countdownTimer1
            // 
            this.countdownTimer1.Interval = 1000;
            this.countdownTimer1.Tick += new System.EventHandler(this.countdownTimer1_Tick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Indigo;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label2.Font = new System.Drawing.Font("Arial Narrow", 26F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(80, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(213, 44);
            this.label2.TabIndex = 5;
            this.label2.Text = "Quiz starts in:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Quiz_Game_Project.Properties.Resources.timer;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(373, 386);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblScreenTimer1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Form4";
            this.Text = "Form4";
            this.Load += new System.EventHandler(this.Form4_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblScreenTimer1;
        private System.Windows.Forms.Timer countdownTimer1;
        private System.Windows.Forms.Label label2;
    }
}