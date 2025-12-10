namespace Bai04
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
            this.Fontlb = new System.Windows.Forms.Label();
            this.Fontcb = new System.Windows.Forms.ComboBox();
            this.Sizecb = new System.Windows.Forms.ComboBox();
            this.Sizelb = new System.Windows.Forms.Label();
            this.Colorlb = new System.Windows.Forms.Label();
            this.Colorbtn = new System.Windows.Forms.Button();
            this.Boldckb = new System.Windows.Forms.CheckBox();
            this.UnderLckb = new System.Windows.Forms.CheckBox();
            this.Italicckb = new System.Windows.Forms.CheckBox();
            this.AlignTextgb = new System.Windows.Forms.GroupBox();
            this.Rightrbtn = new System.Windows.Forms.RadioButton();
            this.Centerrbtn = new System.Windows.Forms.RadioButton();
            this.Leftrbtn = new System.Windows.Forms.RadioButton();
            this.Resulttb = new System.Windows.Forms.TextBox();
            this.AlignTextgb.SuspendLayout();
            this.SuspendLayout();
            // 
            // Fontlb
            // 
            this.Fontlb.AutoSize = true;
            this.Fontlb.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Fontlb.Location = new System.Drawing.Point(12, 58);
            this.Fontlb.Name = "Fontlb";
            this.Fontlb.Size = new System.Drawing.Size(55, 26);
            this.Fontlb.TabIndex = 0;
            this.Fontlb.Text = "Font";
            // 
            // Fontcb
            // 
            this.Fontcb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Fontcb.FormattingEnabled = true;
            this.Fontcb.Location = new System.Drawing.Point(83, 58);
            this.Fontcb.MaximumSize = new System.Drawing.Size(300, 0);
            this.Fontcb.Name = "Fontcb";
            this.Fontcb.Size = new System.Drawing.Size(220, 24);
            this.Fontcb.TabIndex = 1;
            this.Fontcb.SelectedIndexChanged += new System.EventHandler(this.Fontcb_SelectedIndexChanged);
            // 
            // Sizecb
            // 
            this.Sizecb.FormattingEnabled = true;
            this.Sizecb.Location = new System.Drawing.Point(568, 58);
            this.Sizecb.MaximumSize = new System.Drawing.Size(300, 0);
            this.Sizecb.Name = "Sizecb";
            this.Sizecb.Size = new System.Drawing.Size(68, 24);
            this.Sizecb.TabIndex = 3;
            this.Sizecb.TextChanged += new System.EventHandler(this.Sizecb_TextChanged);
            // 
            // Sizelb
            // 
            this.Sizelb.AutoSize = true;
            this.Sizelb.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Sizelb.Location = new System.Drawing.Point(497, 58);
            this.Sizelb.Name = "Sizelb";
            this.Sizelb.Size = new System.Drawing.Size(55, 26);
            this.Sizelb.TabIndex = 2;
            this.Sizelb.Text = "Size";
            // 
            // Colorlb
            // 
            this.Colorlb.AutoSize = true;
            this.Colorlb.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Colorlb.Location = new System.Drawing.Point(497, 104);
            this.Colorlb.Name = "Colorlb";
            this.Colorlb.Size = new System.Drawing.Size(64, 26);
            this.Colorlb.TabIndex = 4;
            this.Colorlb.Text = "Color";
            // 
            // Colorbtn
            // 
            this.Colorbtn.Location = new System.Drawing.Point(568, 104);
            this.Colorbtn.MaximumSize = new System.Drawing.Size(30, 30);
            this.Colorbtn.MinimumSize = new System.Drawing.Size(30, 30);
            this.Colorbtn.Name = "Colorbtn";
            this.Colorbtn.Size = new System.Drawing.Size(30, 30);
            this.Colorbtn.TabIndex = 5;
            this.Colorbtn.UseVisualStyleBackColor = true;
            this.Colorbtn.Click += new System.EventHandler(this.Colorbtn_Click);
            // 
            // Boldckb
            // 
            this.Boldckb.AutoSize = true;
            this.Boldckb.Font = new System.Drawing.Font("Times New Roman", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Boldckb.Location = new System.Drawing.Point(17, 101);
            this.Boldckb.Name = "Boldckb";
            this.Boldckb.Size = new System.Drawing.Size(49, 29);
            this.Boldckb.TabIndex = 7;
            this.Boldckb.Text = "B";
            this.Boldckb.UseVisualStyleBackColor = true;
            this.Boldckb.CheckedChanged += new System.EventHandler(this.Boldckb_CheckedChanged);
            // 
            // UnderLckb
            // 
            this.UnderLckb.AutoSize = true;
            this.UnderLckb.Font = new System.Drawing.Font("Times New Roman", 13.2F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UnderLckb.Location = new System.Drawing.Point(121, 101);
            this.UnderLckb.Name = "UnderLckb";
            this.UnderLckb.Size = new System.Drawing.Size(49, 29);
            this.UnderLckb.TabIndex = 8;
            this.UnderLckb.Text = "U";
            this.UnderLckb.UseVisualStyleBackColor = true;
            this.UnderLckb.CheckedChanged += new System.EventHandler(this.UnderLckb_CheckedChanged);
            // 
            // Italicckb
            // 
            this.Italicckb.AutoSize = true;
            this.Italicckb.Font = new System.Drawing.Font("Times New Roman", 13.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Italicckb.Location = new System.Drawing.Point(73, 101);
            this.Italicckb.Name = "Italicckb";
            this.Italicckb.Size = new System.Drawing.Size(41, 29);
            this.Italicckb.TabIndex = 9;
            this.Italicckb.Text = "I";
            this.Italicckb.UseVisualStyleBackColor = true;
            this.Italicckb.CheckedChanged += new System.EventHandler(this.Italicckb_CheckedChanged);
            // 
            // AlignTextgb
            // 
            this.AlignTextgb.Controls.Add(this.Rightrbtn);
            this.AlignTextgb.Controls.Add(this.Centerrbtn);
            this.AlignTextgb.Controls.Add(this.Leftrbtn);
            this.AlignTextgb.Location = new System.Drawing.Point(12, 158);
            this.AlignTextgb.Name = "AlignTextgb";
            this.AlignTextgb.Size = new System.Drawing.Size(158, 111);
            this.AlignTextgb.TabIndex = 10;
            this.AlignTextgb.TabStop = false;
            this.AlignTextgb.Text = "Align Text";
            // 
            // Rightrbtn
            // 
            this.Rightrbtn.AutoSize = true;
            this.Rightrbtn.Location = new System.Drawing.Point(6, 73);
            this.Rightrbtn.Name = "Rightrbtn";
            this.Rightrbtn.Size = new System.Drawing.Size(59, 20);
            this.Rightrbtn.TabIndex = 2;
            this.Rightrbtn.TabStop = true;
            this.Rightrbtn.Text = "Right";
            this.Rightrbtn.UseVisualStyleBackColor = true;
            this.Rightrbtn.CheckedChanged += new System.EventHandler(this.Rightrbtn_CheckedChanged);
            // 
            // Centerrbtn
            // 
            this.Centerrbtn.AutoSize = true;
            this.Centerrbtn.Location = new System.Drawing.Point(6, 47);
            this.Centerrbtn.Name = "Centerrbtn";
            this.Centerrbtn.Size = new System.Drawing.Size(67, 20);
            this.Centerrbtn.TabIndex = 1;
            this.Centerrbtn.TabStop = true;
            this.Centerrbtn.Text = "Center";
            this.Centerrbtn.UseVisualStyleBackColor = true;
            this.Centerrbtn.CheckedChanged += new System.EventHandler(this.Centerrbtn_CheckedChanged);
            // 
            // Leftrbtn
            // 
            this.Leftrbtn.AutoSize = true;
            this.Leftrbtn.Location = new System.Drawing.Point(6, 21);
            this.Leftrbtn.Name = "Leftrbtn";
            this.Leftrbtn.Size = new System.Drawing.Size(49, 20);
            this.Leftrbtn.TabIndex = 0;
            this.Leftrbtn.TabStop = true;
            this.Leftrbtn.Text = "Left";
            this.Leftrbtn.UseVisualStyleBackColor = true;
            this.Leftrbtn.CheckedChanged += new System.EventHandler(this.Leftrbtn_CheckedChanged);
            // 
            // Resulttb
            // 
            this.Resulttb.Location = new System.Drawing.Point(202, 158);
            this.Resulttb.Multiline = true;
            this.Resulttb.Name = "Resulttb";
            this.Resulttb.ReadOnly = true;
            this.Resulttb.Size = new System.Drawing.Size(434, 193);
            this.Resulttb.TabIndex = 11;
            this.Resulttb.Text = "Hello";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(649, 363);
            this.Controls.Add(this.Resulttb);
            this.Controls.Add(this.AlignTextgb);
            this.Controls.Add(this.Italicckb);
            this.Controls.Add(this.UnderLckb);
            this.Controls.Add(this.Boldckb);
            this.Controls.Add(this.Colorbtn);
            this.Controls.Add(this.Colorlb);
            this.Controls.Add(this.Sizecb);
            this.Controls.Add(this.Sizelb);
            this.Controls.Add(this.Fontcb);
            this.Controls.Add(this.Fontlb);
            this.Name = "Form1";
            this.Text = "Text Formatter";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.AlignTextgb.ResumeLayout(false);
            this.AlignTextgb.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Fontlb;
        private System.Windows.Forms.ComboBox Fontcb;
        private System.Windows.Forms.ComboBox Sizecb;
        private System.Windows.Forms.Label Sizelb;
        private System.Windows.Forms.Label Colorlb;
        private System.Windows.Forms.Button Colorbtn;
        private System.Windows.Forms.CheckBox Boldckb;
        private System.Windows.Forms.CheckBox UnderLckb;
        private System.Windows.Forms.CheckBox Italicckb;
        private System.Windows.Forms.GroupBox AlignTextgb;
        private System.Windows.Forms.RadioButton Rightrbtn;
        private System.Windows.Forms.RadioButton Centerrbtn;
        private System.Windows.Forms.RadioButton Leftrbtn;
        private System.Windows.Forms.TextBox Resulttb;
    }
}