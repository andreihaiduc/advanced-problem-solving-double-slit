using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Double_Slit_Experiment
{
    public partial class Form1 : Form
    {
        WaveSimulation simulation = new WaveSimulation();   // the business logic for waves
        ParticleSimulation particles;                       // the business logic for photons
        bool particleMode = false;                          // false = waves, true = photons
        Stopwatch clock = new Stopwatch();

        // ---- only for drawing ----
        Color waveColor = Color.FromArgb(55, 0, 255);
        int[] colors = new int[256];    // table: brightness 0..255 -> color
        int[] pixels;
        Bitmap bitmap;
        int backColor;                  // background color of the panel
        string lastError = "";          // the last error message shown to the user

        public Form1()
        {
            InitializeComponent();
            particles = new ParticleSimulation(simulation, Environment.TickCount & 0xFFFF);
            Application.ThreadException += ShowError;
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // double buffering on the panels (makes the drawings and the animations smoother)
            PropertyInfo prop = typeof(Panel).GetProperty("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance);
            prop.SetValue(panel1, true, null);
            prop.SetValue(panel2, true, null);

            trackBar2.Minimum = Validation.MinWavelength;
            trackBar2.Maximum = Validation.MaxWavelength;

            trackBar3.Minimum = Validation.MinSlitWidth;
            trackBar3.Maximum = Validation.MaxSlitWidth;

            trackBar4.Minimum = Validation.MinSlitDistance;
            trackBar4.Maximum = Validation.MaxSlitDistance;

            button1.BackColor = Color.Red;
            timer1.Enabled = false;
            timer1.Interval = 15;       // ~60 fps

            // wavelength slider: values in nm (visible light)
            trackBar2.Minimum = 380;
            trackBar2.Maximum = 750;
            trackBar2.Value = 430;
            trackBar2.TickFrequency = 20;

            // slit width slider (pixels)
            trackBar3.Minimum = 10;
            trackBar3.Maximum = 60;
            trackBar3.Value = simulation.SlitWidth;
            trackBar3.TickFrequency = 5;

            // slit distance slider (pixels)
            // the minimum (80) is bigger than the maximum width (60), so the slits never overlap
            trackBar4.Minimum = 80;
            trackBar4.Maximum = 160;
            trackBar4.Value = simulation.SlitDistance;
            trackBar4.TickFrequency = 10;

            // number of slits
            radioButton1.Text = "2 slits";
            radioButton2.Text = "3 slits";
            radioButton1.Checked = true;

            // connect the new controls with their methods
            trackBar3.Scroll += trackBar3_Scroll;
            trackBar3.MouseUp += Slits_MouseUp;
            trackBar4.Scroll += trackBar4_Scroll;
            trackBar4.MouseUp += Slits_MouseUp;
            radioButton1.CheckedChanged += Slits_CheckedChanged;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            button3.Click += button3_Click;

            label4.Text = "Slit width: " + trackBar3.Value + " px";
            label5.Text = "Slit distance: " + trackBar4.Value + " px";

            // the graph is placed right next to the simulation, with the same height
            panel2.Top = panel1.Top;
            panel2.Height = panel1.Height;
            panel2.Left = panel1.Right + 20;
            panel2.Width = 220;

            // the technical data is written under the graph
            label3.AutoSize = true;
            label3.Left = panel2.Left;
            label3.Top = panel2.Bottom + 10;
            label3.Text = "";

            simulation.SetWavelength(LightConverter.NmToPixels(trackBar2.Value));
            waveColor = LightConverter.WavelengthToColor(trackBar2.Value);
            label2.Text = "Wavelength: " + trackBar2.Value + " nm";

            BuildColors();
            ShowSpeed();
            PlaceControls();
        }

        // Called for any error that was not expected: shows a message instead of closing the application.
        void ShowError(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            // the same error is shown only once, even if it comes back at every frame
            if (e.Exception.Message == lastError)
            {
                return;
            }
            lastError = e.Exception.Message;

            timer1.Stop();
            button1.BackColor = Color.Red;
            MessageBox.Show(e.Exception.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Places the controls under the simulation, on two columns, so everything fits on the monitor.
        void PlaceControls()
        {
            int col1 = panel1.Left;             // first column
            int col2 = panel1.Left + 360;       // second column

            // first row: number of slits and the Colors button
            int row1 = panel1.Bottom + 4;
            groupBox1.Text = "Number of slits";
            groupBox1.SetBounds(col1, row1, 330, 50);
            groupBox1.BringToFront();

            // the radio buttons are inside the group box, so their position is measured from its corner
            radioButton1.AutoSize = true;
            radioButton2.AutoSize = true;
            radioButton1.Location = new Point(15, 20);
            radioButton2.Location = new Point(140, 20);

            button2.SetBounds(col2, row1 + 12, 100, 34);

            // the Reset button and the Particles check box, next to the Colors button
            button3.Parent = this;
            button3.Text = "Reset";
            button3.SetBounds(col2 + 110, row1 + 12, 100, 34);
            checkBox1.Parent = this;
            checkBox1.AutoSize = true;
            checkBox1.Text = "Particles";
            checkBox1.Location = new Point(col2 + 225, row1 + 18);

            // second row: speed and slit width
            int row2 = row1 + 58;
            label1.Location = new Point(col1, row2);
            trackBar1.SetBounds(col1, row2 + 22, 330, 45);
            label4.Location = new Point(col2, row2);
            trackBar3.SetBounds(col2, row2 + 22, 330, 45);

            // third row: wavelength and slit distance
            int row3 = row2 + 70;
            label2.Location = new Point(col1, row3);
            trackBar2.SetBounds(col1, row3 + 22, 330, 45);
            label5.Location = new Point(col2, row3);
            trackBar4.SetBounds(col2, row3 + 22, 330, 45);

            // if the monitor is still too small, the form gets scroll bars
            this.AutoScroll = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (button1.BackColor == Color.Red)
            {
                button1.BackColor = Color.LightGreen;
                clock.Restart();
                timer1.Start();
            }
            else
            {
                button1.BackColor = Color.Red;
                timer1.Stop();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = waveColor;

            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                waveColor = colorDialog1.Color;   // chosen color
                BuildColors();                    // rebuild the color table
                panel1.Invalidate();              // redraw the panel with the new color
                panel2.Invalidate();
            }
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            // the position of the slider, from 0 to 1, becomes a speed between the two limits
            double t = (trackBar1.Value - trackBar1.Minimum) / (double)(trackBar1.Maximum - trackBar1.Minimum);
            simulation.Speed = Validation.MinSpeed + (Validation.MaxSpeed - Validation.MinSpeed) * t;
            ShowSpeed();
        }

        // Waves are measured in periods per second, photons in photons per second.
        void ShowSpeed()
        {
            if (particleMode)
            {
                label1.Text = "Speed: " + particles.PhotonsPerSecond().ToString("0") + " photons/s";
            }
            else
            {
                label1.Text = "Speed: " + simulation.Speed.ToString("0.0") + " periods/s";
            }
        }

        // switches between waves and photons
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            particleMode = checkBox1.Checked;
            ShowSpeed();
            panel1.Invalidate();
            panel2.Invalidate();
        }

        // the Reset button: the experiment starts again
        private void button3_Click(object sender, EventArgs e)
        {
            simulation.Reset();
            particles.Reset();
            panel1.Invalidate();
            panel2.Invalidate();
        }

        // while the slider is dragged, only the text changes
        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            label2.Text = "Wavelength: " + trackBar2.Value + " nm";
            if (Control.MouseButtons == MouseButtons.None)
            {
                ChangeWavelength();     // moved from the keyboard or with the mouse wheel
            }
        }

        // when the mouse is released, the waves are recomputed once
        private void trackBar2_MouseUp(object sender, MouseEventArgs e)
        {
            ChangeWavelength();
        }

        // Reads the wavelength and sends it to the simulation.
        void ChangeWavelength()
        {
            simulation.SetWavelength(LightConverter.NmToPixels(trackBar2.Value));
            waveColor = LightConverter.WavelengthToColor(trackBar2.Value);
            BuildColors();
            RefreshAll();
        }

        private void trackBar3_Scroll(object sender, EventArgs e)
        {
            label4.Text = "Slit width: " + trackBar3.Value + " px";
            if (Control.MouseButtons == MouseButtons.None)
            {
                ChangeSlits();          // moved from the keyboard or with the mouse wheel
            }
        }

        private void trackBar4_Scroll(object sender, EventArgs e)
        {
            label5.Text = "Slit distance: " + trackBar4.Value + " px";
            if (Control.MouseButtons == MouseButtons.None)
            {
                ChangeSlits();
            }
        }

        // the mouse was released on the slit width or on the slit distance slider
        private void Slits_MouseUp(object sender, MouseEventArgs e)
        {
            ChangeSlits();
        }

        // the user chose 2 slits or 3 slits
        private void Slits_CheckedChanged(object sender, EventArgs e)
        {
            ChangeSlits();
        }

        // Reads the controls and sends the values to the simulation.
        void ChangeSlits()
        {
            int count = 3;
            if (radioButton1.Checked)
            {
                count = 2;
            }
            simulation.SetSlits(count, trackBar3.Value, trackBar4.Value);
            RefreshAll();
        }

        // Called after a parameter changed: the old photons do not match the new waves anymore.
        void RefreshAll()
        {
            particles.Reset();
            UpdateInfo();
            panel1.Invalidate();
            panel2.Invalidate();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // advance by the real elapsed time, not by a fixed step -> smooth motion
            double dt = clock.Elapsed.TotalSeconds;
            if (dt > 0.1)
            {
                dt = 0.1;
            }
            clock.Restart();
            if (particleMode)
            {
                particles.Advance(dt);
            }
            else
            {
                simulation.Advance(dt);
            }
            panel1.Invalidate();
            panel2.Invalidate();    // redraw the graph
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // the waves are being recomputed right now: show the last image and wait
            if (simulation.Busy)
            {
                if (bitmap != null)
                {
                    e.Graphics.DrawImageUnscaled(bitmap, 0, 0);
                }
                return;
            }

            if (panel1.ClientSize.Width < Validation.MinWidth || panel1.ClientSize.Height < Validation.MinHeight)
            {
                return;
            }
            if (panel1.ClientSize.Width != simulation.Width || panel1.ClientSize.Height != simulation.Height)
            {
                ResizeDrawing();
            }

            RenderFrame();
            Graphics g = Graphics.FromImage(bitmap);    // the barrier and the glass are drawn on the image

            int w = simulation.Width;
            int h = simulation.Height;
            int barrierX = simulation.BarrierX;
            int screenX = simulation.ScreenX;

            // the barrier: one piece of wall above each slit and one piece after the last slit
            SolidBrush brush = new SolidBrush(Color.FromArgb(243, 217, 155));
            int wallTop = 0;
            for (int n = 0; n < simulation.SlitCount; n++)
            {
                int slitTop = simulation.SlitCenter[n] - simulation.SlitWidth / 2;
                g.FillRectangle(brush, barrierX, wallTop, WaveSimulation.BarrierWidth, slitTop - wallTop);
                wallTop = slitTop + simulation.SlitWidth;
            }
            g.FillRectangle(brush, barrierX, wallTop, WaveSimulation.BarrierWidth, h - wallTop);
            brush.Dispose();

            // the photons that are flying
            if (particleMode)
            {
                SolidBrush photonBrush = new SolidBrush(waveColor);
                for (int i = 0; i < particles.Flying.Count; i++)
                {
                    Photon p = particles.Flying[i];
                    g.FillEllipse(photonBrush, (int)p.X - 3, (int)p.Y - 3, 6, 6);
                }
                photonBrush.Dispose();
            }

            // outline of the screen (glass seen slightly from the side)
            int top = (int)(h * 0.06);
            Point[] glass = new Point[4];
            glass[0] = new Point(screenX, 0);
            glass[1] = new Point(w - 1, top);
            glass[2] = new Point(w - 1, h - 1 - top);
            glass[3] = new Point(screenX, h - 1);
            Pen pen = new Pen(Color.FromArgb(150, 255, 255, 255), 2);
            g.DrawPolygon(pen, glass);
            pen.Dispose();
            g.Dispose();

            e.Graphics.DrawImageUnscaled(bitmap, 0, 0);
        }

        // Draws the light intensity on the screen as a graph.
        // Each row of the screen is one point: more light = further to the right.
        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            float[] screenLight = simulation.ScreenLight;
            int h = simulation.Height;

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            int gw = panel2.ClientSize.Width;
            int gh = panel2.ClientSize.Height;
            int left = 5;
            int right = gw - 6;
            int plotW = right - left;

            Font small = new Font("Segoe UI", 8);

            // vertical grid lines at 25%, 50% and 75% of the maximum
            Pen gridPen = new Pen(Color.Gainsboro, 1);
            for (int i = 1; i < 4; i++)
            {
                int gx = left + plotW * i / 4;
                g.DrawLine(gridPen, gx, 0, gx, gh);
            }
            gridPen.Dispose();

            // dashed line at the center of the screen
            Pen centerPen = new Pen(Color.Gray, 1);
            centerPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            g.DrawLine(centerPen, left, gh / 2, right, gh / 2);
            centerPen.Dispose();

            // frame of the graph
            Pen framePen = new Pen(Color.Gray, 1);
            g.DrawRectangle(framePen, left, 0, plotW, gh - 1);
            framePen.Dispose();

            // labels
            g.DrawString("Intensity", small, Brushes.Black, left + 4, 4);
            g.DrawString("0", small, Brushes.Gray, left + 2, gh - 18);
            g.DrawString("max", small, Brushes.Gray, right - 26, gh - 18);

            // in the particle mode the graph shows the photons
            if (particleMode)
            {
                if (simulation.Pattern != null)
                {
                    DrawPhotonGraph(g, small, left, plotW, gh);
                }
                small.Dispose();
                return;
            }

            // check if the light has reached the screen
            float maxLight = 0;
            if (screenLight != null)
            {
                for (int y = 0; y < screenLight.Length; y++)
                {
                    if (screenLight[y] > maxLight)
                    {
                        maxLight = screenLight[y];
                    }
                }
            }
            if (screenLight == null || h < 2 || maxLight < 0.01f)
            {
                g.DrawString("No light on the screen yet", small, Brushes.Gray, left + 10, gh / 2 - 20);
                small.Dispose();
                return;
            }

            // the curve: one point for each row of the screen
            Point[] curve = new Point[h];
            for (int y = 0; y < h; y++)
            {
                int px = left + (int)(screenLight[y] * plotW);
                int py = y * (gh - 1) / (h - 1);
                curve[y] = new Point(px, py);
            }

            // area under the curve, filled with the light color
            Point[] area = new Point[h + 2];
            area[0] = new Point(left, 0);
            for (int y = 0; y < h; y++)
            {
                area[y + 1] = curve[y];
            }
            area[h + 1] = new Point(left, gh - 1);
            SolidBrush fill = new SolidBrush(Color.FromArgb(90, waveColor));
            g.FillPolygon(fill, area);
            fill.Dispose();

            // the curve line
            Pen curvePen = new Pen(Color.FromArgb(40, 40, 40), 2);
            g.DrawLines(curvePen, curve);
            curvePen.Dispose();

            small.Dispose();
        }

        // Bars = photons counted on the screen, line = what the wave predicts.
        void DrawPhotonGraph(Graphics g, Font small, int left, int plotW, int gh)
        {
            int h = simulation.Height;
            double full = 0.75 * plotW;     // length of the longest predicted bar

            SolidBrush barBrush = new SolidBrush(Color.FromArgb(140, waveColor));
            for (int bin = 0; bin < particles.Bins.Length; bin++)
            {
                int length = (int)Maths.Min(particles.BarLength(bin) * full, plotW);
                int top = bin * ParticleSimulation.BinSize * gh / h;
                int bottom = (bin + 1) * ParticleSimulation.BinSize * gh / h;
                g.FillRectangle(barBrush, left, top, length, bottom - top - 1);
            }
            barBrush.Dispose();

            Point[] curve = new Point[h];
            for (int y = 0; y < h; y++)
            {
                curve[y] = new Point(left + (int)(simulation.Pattern[y] * full), y * (gh - 1) / (h - 1));
            }
            Pen curvePen = new Pen(Color.FromArgb(40, 40, 40), 2);
            g.DrawLines(curvePen, curve);
            curvePen.Dispose();

            g.DrawString("Photons: " + particles.HitY.Count + " / " + ParticleSimulation.MaxPhotons,
                         small, Brushes.Black, left + 4, 20);
        }

        // Called when the panel changes its size.
        void ResizeDrawing()
        {
            int w = panel1.ClientSize.Width;
            int h = panel1.ClientSize.Height;
            if (bitmap != null)
            {
                bitmap.Dispose();
            }
            bitmap = new Bitmap(w, h, PixelFormat.Format32bppRgb);
            pixels = new int[w * h];
            backColor = panel1.BackColor.ToArgb();

            simulation.SetSize(w, h);
            particles.Reset();
            UpdateInfo();
        }

        // Writes the technical data of the simulation under the graph.
        void UpdateInfo()
        {
            if (simulation.Width == 0)
            {
                return;     // nothing was computed yet
            }

            int gap = simulation.SlitDistance - simulation.SlitWidth;   // the wall between two slits

            label3.Text = "Technical data" + "\n"
                        + "Wavelength: " + trackBar2.Value + " nm (" + simulation.Lambda + " px)" + "\n"
                        + "Slits: " + simulation.SlitCount + " x " + simulation.SlitWidth + " px" + "\n"
                        + "Slit distance d: " + simulation.SlitDistance + " px (gap " + gap + " px)" + "\n"
                        + "Slits to screen L: " + simulation.DistanceToScreen() + " px" + "\n"
                        + "Fringe spacing: λ·L / d ≈ " + simulation.FringeSpacing().ToString("0") + " px" + "\n"
                        + "Bright fringes on screen: " + simulation.BrightFringes;
        }

        // Turns the light computed by the simulation into an image.
        void RenderFrame()
        {
            if (!particleMode)
            {
                simulation.ComputeFrame();
            }
            Parallel.For(0, simulation.Height, RenderRow);
            if (particleMode)
            {
                DrawHits();
            }

            Rectangle area = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
            BitmapData data = bitmap.LockBits(area, ImageLockMode.WriteOnly, bitmap.PixelFormat);
            Marshal.Copy(pixels, 0, data.Scan0, pixels.Length);
            bitmap.UnlockBits(data);
        }

        // Draws a small dot (2 x 2 pixels) for each photon that hit the screen.
        void DrawHits()
        {
            int w = simulation.Width;
            int h = simulation.Height;
            int color = waveColor.ToArgb();
            for (int i = 0; i < particles.HitY.Count; i++)
            {
                double t = particles.HitX[i] / (double)WaveSimulation.ScreenWidth;
                double scale = 1 - 0.12 * t;        // the same perspective as in ScreenPixel
                int x = simulation.ScreenX + particles.HitX[i];
                int y = (int)(h / 2 + (particles.HitY[i] - h / 2) * scale);
                if (x < w - 1 && y < h - 1)
                {
                    pixels[y * w + x] = color;
                    pixels[y * w + x + 1] = color;
                    pixels[(y + 1) * w + x] = color;
                    pixels[(y + 1) * w + x + 1] = color;
                }
            }
        }

        // Colors one row of pixels (row y).
        void RenderRow(int y)
        {
            for (int x = 0; x < simulation.Width; x++)
            {
                int i = y * simulation.Width + x;
                if (x >= simulation.ScreenX)
                {
                    pixels[i] = ScreenPixel(x, y);                      // the screen on the right
                }
                else if (particleMode)
                {
                    pixels[i] = Color.Black.ToArgb();                   // the photons are drawn later
                }
                else
                {
                    pixels[i] = colors[simulation.Brightness[i]];       // the waves
                }
            }
        }

        // Color of a pixel on the screen. The screen is drawn tilted:
        // towards the right it gets shorter and darker, like a glass seen from the side.
        int ScreenPixel(int x, int y)
        {
            int h = simulation.Height;
            double t = (x - simulation.ScreenX) / (double)WaveSimulation.ScreenWidth;   // 0 = left edge, 1 = right edge
            double scale = 1 - 0.12 * t;                      // perspective
            int srcY = (int)(h / 2 + (y - h / 2) / scale);    // which screen row is visible here
            if (srcY < 0 || srcY >= h)
            {
                return backColor;                             // above / below the glass
            }

            double light = 0;       // in the particle mode the screen is dark, only the photons light it
            if (!particleMode)
            {
                light = simulation.ScreenLight[srcY];
            }
            double f = (0.12 + 0.88 * light) * (1 - 0.3 * t);
            Color col = Color.FromArgb((int)(waveColor.R * f), (int)(waveColor.G * f), (int)(waveColor.B * f));
            return col.ToArgb();
        }

        // 0 = black, 128 = zero field, 255 = maximum
        void BuildColors()
        {
            for (int i = 0; i < 256; i++)
            {
                double t = i / 255.0;
                double f = 0.03 + 0.97 * t * Maths.Sqrt(Maths.Sqrt(t));   // ~ t^1.25
                Color col = Color.FromArgb((int)(waveColor.R * f), (int)(waveColor.G * f), (int)(waveColor.B * f));
                colors[i] = col.ToArgb();
            }
        }
    }
}