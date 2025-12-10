using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai06
{ 
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            FontInit();
        }

        private void FontInit()
        {
            Fontlb.DrawMode = DrawMode.OwnerDrawVariable; // này để bật chế độ tự vẽ phần tử

            foreach (FontFamily fontFamily in FontFamily.Families)
            {
                Fontlb.Items.Add(fontFamily.Name);
            }

        }

        private void Fontlb_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            string str = Fontlb.Items[e.Index].ToString();
            Font font = new Font(str, 12);
            e.Graphics.DrawString(str, font, new SolidBrush(ForeColor), e.Bounds.X + 2, e.Bounds.Y-4);
        }

    }
}
