using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai09
{
    public partial class Form1: Form
    {
        private Point point = new Point(200, 100);
        private float size = 200;
        public Form1()
        {
            InitializeComponent();
            comboBox1.SelectedIndex = 0;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.Invalidate();
        }


        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            switch (comboBox1.Text)
            {
                case "Square":
                    g.DrawRectangle(Pens.Black, point.X, point.Y, size, size);
                    break;
                case "Filled Square":
                    g.FillRectangle(Brushes.Black, point.X, point.Y, size, size);
                    break;
                case "Circle":
                    g.DrawEllipse(Pens.Black, point.X, point.Y, size, size);
                    break;
                case "Filled Circle":
                    g.FillEllipse(Brushes.Black, point.X, point.Y, size, size);
                    break;
                case "Ellipse":
                    g.DrawEllipse(Pens.Black, point.X, point.Y, size * 1.5f, size);
                    break;
                case "Filled Ellipse":
                    g.FillEllipse(Brushes.Black, point.X, point.Y, size * 1.5f, size);
                    break;
                case "Pie":
                    g.DrawPie(Pens.Black, point.X, point.Y, size, size, -90, 45);
                    break;
                case "Filled Pie":
                    g.FillPie(Brushes.Black, point.X, point.Y, size, size, -90, 45);
                    break;
            }
        }
    }
}
