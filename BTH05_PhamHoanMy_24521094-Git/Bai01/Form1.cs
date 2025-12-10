using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai04
{
    public partial class Form1 : Form
    {
        string curFont;
        float curSize = 13;
        bool isBold = false;
        bool isItalic = false;
        bool isUnderLine = false;
        Color curColor = Color.Black;

        public Form1()
        {
            InitializeComponent();
        }

        private void FontInit()
        {
            foreach (FontFamily font in FontFamily.Families)
            {
                Fontcb.Items.Add(font.Name);
            }
            Fontcb.SelectedIndex = 0;
            curFont = Fontcb.SelectedItem.ToString();
        }

        private void SizeInit()
        {
            int[] SizeList = { 1, 2, 4, 8, 9, 10, 12, 14, 16, 32, 64 };

            for (int i = 0; i < SizeList.Length; i++)
            {
                Sizecb.Items.Add(SizeList[i].ToString());
            }
            Sizecb.SelectedIndex = 9;
        }

        private void ColorInit()
        {
            curColor = Color.Black;
            Colorbtn.BackColor = curColor;
        }

        private void AlignInit()
        {
            Leftrbtn.Checked = true;
        }

        private void UpdateResultTextBox()
        {
            try
            {
                // Tạo FontStyle
                FontStyle style = FontStyle.Regular;
                if (isBold) style |= FontStyle.Bold;
                if (isItalic) style |= FontStyle.Italic;
                if (isUnderLine) style |= FontStyle.Underline;

                // Tạo font mới với các thuộc tính
                Resulttb.Font = new Font(curFont, curSize, style);

                // Cập nhật màu chữ
                Resulttb.ReadOnly = false;
                Resulttb.ForeColor = curColor;
                // Cập nhật canh lề
                if (Leftrbtn.Checked)
                    Resulttb.TextAlign = HorizontalAlignment.Left;
                else if (Centerrbtn.Checked)
                    Resulttb.TextAlign = HorizontalAlignment.Center;
                else if (Rightrbtn.Checked)
                    Resulttb.TextAlign = HorizontalAlignment.Right;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật font: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FontInit();
            SizeInit();
            AlignInit();
            ColorInit();
            UpdateResultTextBox();
        }

        private void Fontcb_SelectedIndexChanged(object sender, EventArgs e)
        {
            curFont = Fontcb.SelectedItem.ToString();
            UpdateResultTextBox();
        }

        private void Sizecb_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (float.TryParse(Sizecb.Text, out float newSize) && newSize > 0)
                {
                    curSize = newSize;
                    UpdateResultTextBox();
                }
                else
                {
                    MessageBox.Show("Vui lòng nhập kích thước hợp lệ!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Sizecb.Text = curSize.ToString();
                }
            }
            catch
            {
                Sizecb.Text = curSize.ToString();
            }
        }

        private void Boldckb_CheckedChanged(object sender, EventArgs e)
        {
            isBold = Boldckb.Checked;
            UpdateResultTextBox();
        }

        private void Italicckb_CheckedChanged(object sender, EventArgs e)
        {
            isItalic = Italicckb.Checked;
            UpdateResultTextBox();
        }

        private void UnderLckb_CheckedChanged(object sender, EventArgs e)
        {
            isUnderLine = UnderLckb.Checked;
            UpdateResultTextBox();
        }

        private void Colorbtn_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            colorDialog.Color = curColor;

            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                curColor = colorDialog.Color;
                Colorbtn.BackColor = curColor;
                UpdateResultTextBox();
            }
        }

        private void Leftrbtn_CheckedChanged(object sender, EventArgs e)
        {
            if (Leftrbtn.Checked)
                UpdateResultTextBox();
        }

        private void Centerrbtn_CheckedChanged(object sender, EventArgs e)
        {
            if (Centerrbtn.Checked)
                UpdateResultTextBox();
        }

        private void Rightrbtn_CheckedChanged(object sender, EventArgs e)
        {
            if (Rightrbtn.Checked)
                UpdateResultTextBox();
        }
    }
}