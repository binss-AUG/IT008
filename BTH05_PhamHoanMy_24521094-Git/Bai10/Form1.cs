using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai10
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboDashStyle.DataSource = Enum.GetValues(typeof(DashStyle));
            cboDashStyle.SelectedItem = DashStyle.Custom; 

            for (int i = 1; i <= 20; i++)
            {
                cboWidth.Items.Add(i);
            }
            cboWidth.SelectedItem = 8;

            cboLineJoin.DataSource = Enum.GetValues(typeof(LineJoin));
            cboLineJoin.SelectedItem = LineJoin.Round;

            cboDashCap.DataSource = Enum.GetValues(typeof(DashCap));
            cboDashCap.SelectedItem = DashCap.Triangle;

            cboStartCap.DataSource = Enum.GetValues(typeof(LineCap));
            cboStartCap.SelectedItem = LineCap.ArrowAnchor; // Mũi tên như ảnh mới

            cboEndCap.DataSource = Enum.GetValues(typeof(LineCap));
            cboEndCap.SelectedItem = LineCap.DiamondAnchor;

            cboDashStyle.SelectedIndexChanged += new EventHandler(OnControlValueChanged);
            cboWidth.SelectedIndexChanged += new EventHandler(OnControlValueChanged);
            cboLineJoin.SelectedIndexChanged += new EventHandler(OnControlValueChanged);
            cboDashCap.SelectedIndexChanged += new EventHandler(OnControlValueChanged);
            cboStartCap.SelectedIndexChanged += new EventHandler(OnControlValueChanged);
            cboEndCap.SelectedIndexChanged += new EventHandler(OnControlValueChanged);
        }

        private void OnControlValueChanged(object sender, EventArgs e)
        {
            panelCanvas.Invalidate();
        }

        private void panelCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (cboDashStyle.SelectedItem == null || cboWidth.SelectedItem == null) return;

            Graphics canvasGraphics = e.Graphics;
            canvasGraphics.SmoothingMode = SmoothingMode.AntiAlias;

            DashStyle selectedDashStyle = (DashStyle)cboDashStyle.SelectedItem;
            int penWidth = (int)cboWidth.SelectedItem;
            LineJoin selectedLineJoin = (LineJoin)cboLineJoin.SelectedItem;
            DashCap selectedDashCap = (DashCap)cboDashCap.SelectedItem;
            LineCap selectedStartCap = (LineCap)cboStartCap.SelectedItem;
            LineCap selectedEndCap = (LineCap)cboEndCap.SelectedItem;

            using (Pen drawingPen = new Pen(Color.Red, penWidth))
            {
                drawingPen.DashStyle = selectedDashStyle;

                if (selectedDashStyle == DashStyle.Custom)
                {
                    drawingPen.DashPattern = new float[] { 2.0F, 1.0F };
                }

                drawingPen.LineJoin = selectedLineJoin;
                drawingPen.StartCap = selectedStartCap;
                drawingPen.EndCap = selectedEndCap;

                if (selectedDashStyle != DashStyle.Solid)
                {
                    drawingPen.DashCap = selectedDashCap;
                }

                Point startPoint1 = new Point(20, 20);
                Point endPoint1 = new Point(150, 150);
                canvasGraphics.DrawLine(drawingPen, startPoint1, endPoint1);

                int startX = 200;
                int startY = 180;

                Point p1 = new Point(startX, startY);
                Point p2 = new Point(startX + 60, startY + 140);
                Point p3 = new Point(startX + 140, startY + 10); 

                Point[] vShapePoints = { p1, p2, p3};
                canvasGraphics.DrawLines(drawingPen, vShapePoints);
            }
        }
    }
}
