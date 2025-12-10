namespace Bai06
{
    partial class Form1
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
            this.Fontlb = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // Fontlb
            // 
            this.Fontlb.FormattingEnabled = true;
            this.Fontlb.ItemHeight = 16;
            this.Fontlb.Location = new System.Drawing.Point(12, 16);
            this.Fontlb.Name = "Fontlb";
            this.Fontlb.Size = new System.Drawing.Size(477, 500);
            this.Fontlb.TabIndex = 0;
            this.Fontlb.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.Fontlb_DrawItem);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(501, 533);
            this.Controls.Add(this.Fontlb);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox Fontlb;
    }
}

