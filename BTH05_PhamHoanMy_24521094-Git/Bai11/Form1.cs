using System;
using System.Drawing;
using System.Drawing.Drawing2D; 
using System.Windows.Forms;

namespace Bai11
{
    public partial class Form1 : Form
    {
        private Bitmap _mainBitmap;     
        private Point _startPoint;       
        private Point _endPoint;         
        private bool _isDrawing = false; 

        private Color _penColor = Color.Black; 
        private Image _textureImage;           

        public Form1()
        {
            InitializeComponent();

            this.Load += Form1_Load;

            this.Colorbtn.Click += Colorbtn_Click;

            this.drawpanel.MouseDown += Drawpanel_MouseDown;
            this.drawpanel.MouseMove += Drawpanel_MouseMove;
            this.drawpanel.MouseUp += Drawpanel_MouseUp;
            this.drawpanel.Paint += Drawpanel_Paint;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _mainBitmap = new Bitmap(drawpanel.Width, drawpanel.Height);

            using (Graphics g = Graphics.FromImage(_mainBitmap))
            {
                g.Clear(Color.White);
            }

            drawpanel.Image = _mainBitmap;

            _textureImage = CreateSampleTexture();
        }

        private Image CreateSampleTexture()
        {
            Bitmap bmp = new Bitmap(20, 20);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.FillRectangle(Brushes.Gray, 0, 0, 10, 10);
                g.FillRectangle(Brushes.Gray, 10, 10, 10, 10);
            }
            return bmp;
        }

        private void Colorbtn_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            if (cd.ShowDialog() == DialogResult.OK)
            {
                _penColor = cd.Color;
                Colorbtn.BackColor = _penColor;
            }
        }

        private void Drawpanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _isDrawing = true;
                _startPoint = e.Location;
            }
        }

        private void Drawpanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDrawing)
            {
                _endPoint = e.Location;
                drawpanel.Invalidate();
            }
        }

        private void Drawpanel_MouseUp(object sender, MouseEventArgs e)
        {
            if (_isDrawing)
            {
                _isDrawing = false;
                _endPoint = e.Location;

                using (Graphics g = Graphics.FromImage(_mainBitmap))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    DrawShape(g);
                }

                drawpanel.Invalidate();
            }
        }

        private void Drawpanel_Paint(object sender, PaintEventArgs e)
        {

            if (_isDrawing)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                DrawShape(e.Graphics);
            }
        }

        private void DrawShape(Graphics g)
        {
            int penWidth = 1;
            int.TryParse(Widthtb.Text, out penWidth);

            using (Pen p = new Pen(_penColor, penWidth))
            {
                if (Linerbtn.Checked)
                {
                    g.DrawLine(p, _startPoint, _endPoint);
                }
                else
                {
                    Rectangle rect = GetRect(_startPoint, _endPoint);
                    using (Brush b = GetCurrentBrush(rect))
                    {
                        if (Rectrbtn.Checked)
                        {
                            g.FillRectangle(b, rect);
                        }
                        else if (Ellipserbtn.Checked)
                        {
                            g.FillEllipse(b, rect);
                        }
                    }
                }
            }
        }

        private Brush GetCurrentBrush(Rectangle rect)
        {
            if (Solidrbtn.Checked)
                return new SolidBrush(Color.Green);

            if (Hatchrbtn.Checked)
                return new HatchBrush(HatchStyle.Horizontal, Color.Blue, Color.Green); 

            if (Texturerbtn.Checked)
            {
                if (_textureImage != null)
                    return new TextureBrush(_textureImage);
                return new SolidBrush(Color.Gray);
            }

            if (Gradientrbtn.Checked)
            {
                if (rect.Width > 0 && rect.Height > 0)
                    return new LinearGradientBrush(rect, Color.Red, Color.Green, LinearGradientMode.Vertical); 

                return new SolidBrush(Color.Green);
            }

            return new SolidBrush(Color.Green); 
        }

        private Rectangle GetRect(Point p1, Point p2)
        {
            return new Rectangle(
                Math.Min(p1.X, p2.X),
                Math.Min(p1.Y, p2.Y),
                Math.Abs(p1.X - p2.X),
                Math.Abs(p1.Y - p2.Y)
            );
        }
    }
}