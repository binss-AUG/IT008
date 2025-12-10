namespace Bai11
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
            this.drawpanel = new System.Windows.Forms.PictureBox();
            this.Shapegb = new System.Windows.Forms.GroupBox();
            this.Pengb = new System.Windows.Forms.GroupBox();
            this.Brushgb = new System.Windows.Forms.GroupBox();
            this.Linerbtn = new System.Windows.Forms.RadioButton();
            this.Rectrbtn = new System.Windows.Forms.RadioButton();
            this.Ellipserbtn = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.Widthtb = new System.Windows.Forms.TextBox();
            this.Colorbtn = new System.Windows.Forms.Button();
            this.Texturerbtn = new System.Windows.Forms.RadioButton();
            this.Hatchrbtn = new System.Windows.Forms.RadioButton();
            this.Solidrbtn = new System.Windows.Forms.RadioButton();
            this.Gradientrbtn = new System.Windows.Forms.RadioButton();
            this.Shapegb.SuspendLayout();
            this.Pengb.SuspendLayout();
            this.Brushgb.SuspendLayout();
            this.SuspendLayout();
            // 
            // drawpanel
            // 
            this.drawpanel.BackColor = System.Drawing.Color.White;
            this.drawpanel.Location = new System.Drawing.Point(221, 1);
            this.drawpanel.Name = "drawpanel";
            this.drawpanel.Size = new System.Drawing.Size(825, 582);
            this.drawpanel.TabIndex = 3;
            // 
            // Shapegb
            // 
            this.Shapegb.Controls.Add(this.Ellipserbtn);
            this.Shapegb.Controls.Add(this.Rectrbtn);
            this.Shapegb.Controls.Add(this.Linerbtn);
            this.Shapegb.Location = new System.Drawing.Point(12, 12);
            this.Shapegb.Name = "Shapegb";
            this.Shapegb.Size = new System.Drawing.Size(200, 100);
            this.Shapegb.TabIndex = 0;
            this.Shapegb.TabStop = false;
            this.Shapegb.Text = "Shape";
            // 
            // Pengb
            // 
            this.Pengb.Controls.Add(this.Colorbtn);
            this.Pengb.Controls.Add(this.Widthtb);
            this.Pengb.Controls.Add(this.label1);
            this.Pengb.Location = new System.Drawing.Point(12, 149);
            this.Pengb.Name = "Pengb";
            this.Pengb.Size = new System.Drawing.Size(200, 100);
            this.Pengb.TabIndex = 1;
            this.Pengb.TabStop = false;
            this.Pengb.Text = "Pen";
            // 
            // Brushgb
            // 
            this.Brushgb.Controls.Add(this.Gradientrbtn);
            this.Brushgb.Controls.Add(this.Texturerbtn);
            this.Brushgb.Controls.Add(this.Solidrbtn);
            this.Brushgb.Controls.Add(this.Hatchrbtn);
            this.Brushgb.Location = new System.Drawing.Point(12, 289);
            this.Brushgb.Name = "Brushgb";
            this.Brushgb.Size = new System.Drawing.Size(200, 281);
            this.Brushgb.TabIndex = 1;
            this.Brushgb.TabStop = false;
            this.Brushgb.Text = "Brush";
            // 
            // Linerbtn
            // 
            this.Linerbtn.AutoSize = true;
            this.Linerbtn.Location = new System.Drawing.Point(6, 21);
            this.Linerbtn.Name = "Linerbtn";
            this.Linerbtn.Size = new System.Drawing.Size(53, 20);
            this.Linerbtn.TabIndex = 0;
            this.Linerbtn.TabStop = true;
            this.Linerbtn.Text = "Line";
            this.Linerbtn.UseVisualStyleBackColor = true;
            // 
            // Rectrbtn
            // 
            this.Rectrbtn.AutoSize = true;
            this.Rectrbtn.Location = new System.Drawing.Point(6, 47);
            this.Rectrbtn.Name = "Rectrbtn";
            this.Rectrbtn.Size = new System.Drawing.Size(90, 20);
            this.Rectrbtn.TabIndex = 1;
            this.Rectrbtn.TabStop = true;
            this.Rectrbtn.Text = "Rectangle";
            this.Rectrbtn.UseVisualStyleBackColor = true;
            // 
            // Ellipserbtn
            // 
            this.Ellipserbtn.AutoSize = true;
            this.Ellipserbtn.Location = new System.Drawing.Point(6, 73);
            this.Ellipserbtn.Name = "Ellipserbtn";
            this.Ellipserbtn.Size = new System.Drawing.Size(69, 20);
            this.Ellipserbtn.TabIndex = 2;
            this.Ellipserbtn.TabStop = true;
            this.Ellipserbtn.Text = "Ellipse";
            this.Ellipserbtn.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Width:";
            // 
            // Widthtb
            // 
            this.Widthtb.Location = new System.Drawing.Point(57, 19);
            this.Widthtb.Name = "Widthtb";
            this.Widthtb.Size = new System.Drawing.Size(100, 22);
            this.Widthtb.TabIndex = 1;
            // 
            // Colorbtn
            // 
            this.Colorbtn.Location = new System.Drawing.Point(57, 62);
            this.Colorbtn.Name = "Colorbtn";
            this.Colorbtn.Size = new System.Drawing.Size(75, 23);
            this.Colorbtn.TabIndex = 2;
            this.Colorbtn.Text = "Color...";
            this.Colorbtn.UseVisualStyleBackColor = true;
            // 
            // Texturerbtn
            // 
            this.Texturerbtn.AutoSize = true;
            this.Texturerbtn.Location = new System.Drawing.Point(6, 73);
            this.Texturerbtn.Name = "Texturerbtn";
            this.Texturerbtn.Size = new System.Drawing.Size(107, 20);
            this.Texturerbtn.TabIndex = 5;
            this.Texturerbtn.TabStop = true;
            this.Texturerbtn.Text = "TextureBrush";
            this.Texturerbtn.UseVisualStyleBackColor = true;
            // 
            // Hatchrbtn
            // 
            this.Hatchrbtn.AutoSize = true;
            this.Hatchrbtn.Location = new System.Drawing.Point(6, 47);
            this.Hatchrbtn.Name = "Hatchrbtn";
            this.Hatchrbtn.Size = new System.Drawing.Size(97, 20);
            this.Hatchrbtn.TabIndex = 4;
            this.Hatchrbtn.TabStop = true;
            this.Hatchrbtn.Text = "HatchBrush";
            this.Hatchrbtn.UseVisualStyleBackColor = true;
            // 
            // Solidrbtn
            // 
            this.Solidrbtn.AutoSize = true;
            this.Solidrbtn.Location = new System.Drawing.Point(6, 21);
            this.Solidrbtn.Name = "Solidrbtn";
            this.Solidrbtn.Size = new System.Drawing.Size(93, 20);
            this.Solidrbtn.TabIndex = 3;
            this.Solidrbtn.TabStop = true;
            this.Solidrbtn.Text = "SolidBrush";
            this.Solidrbtn.UseVisualStyleBackColor = true;
            // 
            // Gradientrbtn
            // 
            this.Gradientrbtn.AutoSize = true;
            this.Gradientrbtn.Location = new System.Drawing.Point(6, 99);
            this.Gradientrbtn.Name = "Gradientrbtn";
            this.Gradientrbtn.Size = new System.Drawing.Size(138, 20);
            this.Gradientrbtn.TabIndex = 6;
            this.Gradientrbtn.TabStop = true;
            this.Gradientrbtn.Text = "LineGradientBrush";
            this.Gradientrbtn.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.ClientSize = new System.Drawing.Size(1045, 582);
            this.Controls.Add(this.Brushgb);
            this.Controls.Add(this.Pengb);
            this.Controls.Add(this.Shapegb);
            this.Controls.Add(this.drawpanel);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Shapegb.ResumeLayout(false);
            this.Shapegb.PerformLayout();
            this.Pengb.ResumeLayout(false);
            this.Pengb.PerformLayout();
            this.Brushgb.ResumeLayout(false);
            this.Brushgb.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.PictureBox drawpanel;
        private System.Windows.Forms.GroupBox Shapegb;
        private System.Windows.Forms.GroupBox Pengb;
        private System.Windows.Forms.GroupBox Brushgb;
        private System.Windows.Forms.RadioButton Ellipserbtn;
        private System.Windows.Forms.RadioButton Rectrbtn;
        private System.Windows.Forms.RadioButton Linerbtn;
        private System.Windows.Forms.Button Colorbtn;
        private System.Windows.Forms.TextBox Widthtb;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton Gradientrbtn;
        private System.Windows.Forms.RadioButton Texturerbtn;
        private System.Windows.Forms.RadioButton Solidrbtn;
        private System.Windows.Forms.RadioButton Hatchrbtn;
    }
}

