using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Bai08
{
    public partial class Form1 : Form
    {
        private Timer timer;
        private Point center;
        private int clockRadius = 250;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.Paint += Form1_Paint;

            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();

            center = new Point( 300, 300);
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            DrawClock(g);
        }

        private void DrawClock(Graphics g)
        {
            DateTime now = DateTime.Now;


            DrawHourMarks(g);

            float hourAngle = (now.Hour % 12 + now.Minute / 60f) * 30 - 90; 
            float minuteAngle = (now.Minute + now.Second / 60f) * 6 - 90;    
            float secondAngle = now.Second * 6 - 90;                        

            // Vẽ kim giờ
            DrawHand(g, hourAngle, clockRadius * 0.5f, 3f, Color.White, 0.3f);

            // Vẽ kim phút
            DrawHand(g, minuteAngle, clockRadius * 0.7f, 2.5f, Color.White, 0.2f);

            // Vẽ kim giây
            DrawHand(g, secondAngle, clockRadius * 0.85f, 2f, Color.White, 0.1f);

        }

        private void DrawHourMarks(Graphics g)
        {
            for (int i = 0; i < 60; i++)
            {
                PointF tempPos = new PointF(center.X + (float)Math.Sin( i * (float)Math.PI / 30) * clockRadius,
                                            center.Y - (float)Math.Cos( i * (float)Math.PI / 30) * clockRadius);
                int size = 10;
                if (i % 5 == 0) size = 20;
                DrawDot(g, size, tempPos);
            }
        }

        private void DrawHand(Graphics g, float angle, float length, float width, Color color, float apl)  
        {
            float rad = angle * (float)Math.PI / 180;

            Point endPoint = new Point(center.X + (int)(length * Math.Cos(rad)),
                                       center.Y + (int)(length * Math.Sin(rad)));

            Point tempPoint1 = new Point(center.X + (int)(Math.Sin(rad + (float)Math.PI / width) * apl * length),
                                          center.Y - (int)(Math.Cos(rad + (float)Math.PI / width) * apl * length));

            Point tempPoint2 = new Point(center.X - (int)(Math.Sin(rad  - (float)Math.PI / width) * apl * length),
                                          center.Y + (int)(Math.Cos(rad - (float)Math.PI / width) * apl * length));
            using (Pen handPen = new Pen(color, 1))
            {
                Point[] ret= { center, tempPoint1,  endPoint, tempPoint2};
                g.DrawPolygon(handPen, ret);
            }
        }

        private void DrawDot(Graphics g, float size, PointF pos)
        {
            g.FillEllipse(Brushes.White, pos.X - size/2, pos.Y - size/2, size, size);
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            this.Invalidate();
        }

    }
}