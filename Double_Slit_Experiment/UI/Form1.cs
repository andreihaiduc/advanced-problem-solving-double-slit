using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace Double_Slit_Experiment
{
    /// The window: reacts to the buttons and the sliders and shows the result.
    public partial class Form1 : Form
    {
        WaveSimulation simulation = new WaveSimulation();   // the business logic for waves
        ParticleSimulation particles;                       // the business logic for photons
        bool particleMode = false;                          // false = waves, true = photons
        Stopwatch clock = new Stopwatch();

        // ---- drawing ----
        SimulationRenderer renderer;                        // draws the experiment in panel1
        GraphRenderer graph;                                // draws the graph in panel2
        Color waveColor;                                    // color of the light
        Rectangle controlsCard;                             // the box behind the controls
        Rectangle dataCard;                                 // the box behind the technical data

        string lastError = "";                              // the last error message shown to the user

        /// Creates the window, the simulations and the classes that draw them.
        public Form1()
        {
            InitializeComponent();
            particles = new ParticleSimulation(simulation, Environment.TickCount & 0xFFFF);
            renderer = new SimulationRenderer(simulation, particles);
            graph = new GraphRenderer(simulation, particles);
            Application.ThreadException += ShowError;
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        /// Prepares the controls when the window opens.
        private void Form1_Load(object sender, EventArgs e)
        {
            // double buffering on the panels (makes the drawings and the animations smoother)
            PropertyInfo prop = typeof(Panel).GetProperty("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance);
            prop.SetValue(panel1, true, null);
            prop.SetValue(panel2, true, null);

            button1.BackColor = Color.Red;
            timer1.Enabled = false;
            timer1.Interval = 15;       // ~60 fps

            // wavelength slider: values in nm (visible light)
            trackBar2.Minimum = Validation.MinWavelength;
            trackBar2.Maximum = Validation.MaxWavelength;
            trackBar2.Value = 430;
            trackBar2.TickFrequency = 20;

            // slit width slider (pixels)
            trackBar3.Minimum = Validation.MinSlitWidth;
            trackBar3.Maximum = Validation.MaxSlitWidth;
            trackBar3.Value = simulation.SlitWidth;
            trackBar3.TickFrequency = 5;

            // slit distance slider (pixels)
            trackBar4.Minimum = Validation.MinSlitDistance;
            trackBar4.Maximum = Validation.MaxSlitDistance;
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
            this.Paint += Form1_Paint;
            this.Resize += Form1_Resize;

            label4.Text = "Slit width: " + trackBar3.Value + " px";
            label5.Text = "Slit distance: " + trackBar4.Value + " px";

            label3.Text = "";

            simulation.SetWavelength(LightConverter.NmToPixels(trackBar2.Value));
            waveColor = LightColor.FromWavelength(trackBar2.Value);
            label2.Text = "Wavelength: " + trackBar2.Value + " nm";

            renderer.SetColor(waveColor);
            ShowSpeed();
            ApplyTheme();
            PlaceControls();
        }

        /// Sets the colors and the fonts of all the controls.
        void ApplyTheme()
        {
            this.Text = "Double Slit Experiment";
            this.BackColor = Theme.Background;
            Theme.StyleTitleBar(this);
            panel1.BackColor = Theme.Background;

            Theme.Style(label1);
            Theme.Style(label2);
            Theme.Style(label3);
            Theme.Style(label4);
            Theme.Style(label5);
            Theme.Style(trackBar1);
            Theme.Style(trackBar2);
            Theme.Style(trackBar3);
            Theme.Style(trackBar4);
            Theme.Style(groupBox1);
            Theme.Style(radioButton1);
            Theme.Style(radioButton2);
            Theme.Style(checkBox1);
            Theme.StyleButton(button2);
            Theme.StyleButton(button3);

            // the white corners of the generator picture become transparent
            Bitmap picture = new Bitmap(pictureBox1.Image);
            picture.MakeTransparent(Color.White);
            pictureBox1.Image = picture;
            pictureBox1.BackColor = Theme.Background;

            // the start button is a circle placed on the picture
            button1.Parent = pictureBox1;
            button1.Size = new Size(56, 56);
            GraphicsPath circle = new GraphicsPath();
            circle.AddEllipse(2, 2, 52, 52);
            button1.Region = new Region(circle);
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.Font = Theme.Normal;
            button1.Text = "OFF";
        }

        /// Called for any error that was not expected: shows a message instead of closing the application.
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
            button1.Text = "OFF";
            MessageBox.Show(e.Exception.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// Places everything in the window: the experiment and the graph on top, the controls and the data below.

        void PlaceControls()
        {
            this.AutoScrollPosition = new Point(0, 0);

            // the content is 1240 pixels wide and it stays in the middle of the window
            int x = (this.ClientSize.Width - 1240) / 2;
            if (x < 10)
            {
                x = 10;
            }
            int y = 60;

            // the generator, the experiment and the graph
            pictureBox1.SetBounds(x, y, 111, panel1.Height);
            button1.Location = new Point(27, 210);          // measured from the corner of the picture
            panel1.Location = new Point(x + 111, y);
            panel2.SetBounds(x + 842, y, 398, panel1.Height);

            // the two cards under them
            controlsCard = new Rectangle(x, panel1.Bottom + 12, 822, 156);
            dataCard = new Rectangle(x + 842, panel1.Bottom + 12, 398, 156);
            int top = controlsCard.Top;

            // first column: slits, particles and buttons
            groupBox1.Text = "Number of slits";
            groupBox1.SetBounds(x + 16, top + 8, 240, 54);
            radioButton1.AutoSize = false;
            radioButton2.AutoSize = false;
            radioButton1.SetBounds(16, 22, 90, 24);         // measured from the corner of the group box
            radioButton2.SetBounds(124, 22, 90, 24);
            checkBox1.Parent = this;
            checkBox1.AutoSize = false;
            checkBox1.Text = "Particles";
            checkBox1.SetBounds(x + 32, top + 72, 120, 24);
            button2.SetBounds(x + 16, top + 108, 112, 34);
            button3.Parent = this;
            button3.Text = "Reset";
            button3.SetBounds(x + 144, top + 108, 112, 34);

            // second column: speed and wavelength
            label1.Location = new Point(x + 290, top + 10);
            trackBar1.SetBounds(x + 282, top + 32, 255, 45);
            label2.Location = new Point(x + 290, top + 82);
            trackBar2.SetBounds(x + 282, top + 104, 255, 45);

            // third column: slit width and slit distance
            label4.Location = new Point(x + 562, top + 10);
            trackBar3.SetBounds(x + 554, top + 32, 255, 45);
            label5.Location = new Point(x + 562, top + 82);
            trackBar4.SetBounds(x + 554, top + 104, 255, 45);

            label3.AutoSize = true;
            label3.Location = new Point(dataCard.Left + 16, top + 10);

            // if the monitor is too small, the form gets scroll bars
            this.AutoScroll = true;
            this.Invalidate();
        }

        /// The window has a new size: everything is placed again in the middle.
        private void Form1_Resize(object sender, EventArgs e)
        {
            PlaceControls();
        }

        /// Draws the title, the names of the parts and the two cards.
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            SolidBrush textBrush = new SolidBrush(Theme.Text);
            SolidBrush softBrush = new SolidBrush(Theme.SoftText);
            SolidBrush cardBrush = new SolidBrush(Theme.Card);
            Pen linePen = new Pen(Theme.Line, 1);

            g.DrawString("Double Slit Experiment", Theme.Title, textBrush, pictureBox1.Left - 4, 12);
            g.DrawString("Slits", Theme.Normal, softBrush, panel1.Left + panel1.Width * 2 / 5 - 12, 36);
            g.DrawString("Screen", Theme.Normal, softBrush, panel1.Right - 56, 36);
            g.DrawString("Light on the screen", Theme.Normal, softBrush, panel2.Left, 36);

            g.FillRectangle(cardBrush, controlsCard);
            g.DrawRectangle(linePen, controlsCard);
            g.FillRectangle(cardBrush, dataCard);
            g.DrawRectangle(linePen, dataCard);

            textBrush.Dispose();
            softBrush.Dispose();
            cardBrush.Dispose();
            linePen.Dispose();
        }

        /// The ON / OFF button: starts or stops the light.
        private void button1_Click(object sender, EventArgs e)
        {
            if (button1.BackColor == Color.Red)
            {
                button1.BackColor = Color.LightGreen;
                button1.Text = "ON";
                clock.Restart();
                timer1.Start();
            }
            else
            {
                button1.BackColor = Color.Red;
                button1.Text = "OFF";
                timer1.Stop();
            }
        }

        /// The Colors button: changes the color of the light.
        private void button2_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = waveColor;

            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                waveColor = colorDialog1.Color;   // chosen color
                renderer.SetColor(waveColor);
                panel1.Invalidate();              // redraw the panel with the new color
                panel2.Invalidate();
            }
        }

        /// The speed slider was moved.
        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            // the position of the slider, from 0 to 1, becomes a speed between the two limits
            double t = (trackBar1.Value - trackBar1.Minimum) / (double)(trackBar1.Maximum - trackBar1.Minimum);
            simulation.Speed = Validation.MinSpeed + (Validation.MaxSpeed - Validation.MinSpeed) * t;
            ShowSpeed();
        }

        /// Waves are measured in periods per second, photons in photons per second.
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

        /// Switches between waves and photons.
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            particleMode = checkBox1.Checked;
            ShowSpeed();
            panel1.Invalidate();
            panel2.Invalidate();
        }

        /// The Reset button: the experiment starts again.
        private void button3_Click(object sender, EventArgs e)
        {
            simulation.Reset();
            particles.Reset();
            panel1.Invalidate();
            panel2.Invalidate();
        }

        /// The wavelength slider was moved. While it is dragged, only the text changes.
        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            label2.Text = "Wavelength: " + trackBar2.Value + " nm";
            if (Control.MouseButtons == MouseButtons.None)
            {
                ChangeWavelength();     // moved from the keyboard or with the mouse wheel
            }
        }

        /// The mouse was released on the wavelength slider: the waves are recomputed once.
        private void trackBar2_MouseUp(object sender, MouseEventArgs e)
        {
            ChangeWavelength();
        }

        /// Reads the wavelength and sends it to the simulation.
        void ChangeWavelength()
        {
            simulation.SetWavelength(LightConverter.NmToPixels(trackBar2.Value));
            waveColor = LightColor.FromWavelength(trackBar2.Value);
            renderer.SetColor(waveColor);
            RefreshAll();
        }

        /// The slit width slider was moved.
        private void trackBar3_Scroll(object sender, EventArgs e)
        {
            label4.Text = "Slit width: " + trackBar3.Value + " px";
            if (Control.MouseButtons == MouseButtons.None)
            {
                ChangeSlits();          // moved from the keyboard or with the mouse wheel
            }
        }

        /// The slit distance slider was moved.
        private void trackBar4_Scroll(object sender, EventArgs e)
        {
            label5.Text = "Slit distance: " + trackBar4.Value + " px";
            if (Control.MouseButtons == MouseButtons.None)
            {
                ChangeSlits();
            }
        }

        /// The mouse was released on the slit width or on the slit distance slider.
        private void Slits_MouseUp(object sender, MouseEventArgs e)
        {
            ChangeSlits();
        }

        /// The user chose 2 slits or 3 slits.
        private void Slits_CheckedChanged(object sender, EventArgs e)
        {
            ChangeSlits();
        }

        /// Reads the slit controls and sends the values to the simulation.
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

        /// Called after a parameter changed: the old photons do not match the new waves anymore.
        void RefreshAll()
        {
            particles.Reset();
            UpdateInfo();
            panel1.Invalidate();
            panel2.Invalidate();
        }

        /// Called about 60 times per second: moves the light and redraws.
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

        /// Draws the experiment.
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            int w = panel1.ClientSize.Width;
            int h = panel1.ClientSize.Height;
            if (w < Validation.MinWidth || h < Validation.MinHeight)
            {
                return;
            }

            // the panel has a new size (also the first time)
            if (!simulation.Busy && (w != simulation.Width || h != simulation.Height))
            {
                renderer.Resize(w, h, panel1.BackColor);
                simulation.SetSize(w, h);
                particles.Reset();
                UpdateInfo();
            }

            renderer.Draw(e.Graphics, particleMode);
        }

        /// Draws the graph.
        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            graph.Draw(e.Graphics, panel2.ClientSize.Width, panel2.ClientSize.Height, waveColor, particleMode);
        }

        /// Writes the technical data of the simulation in the right card.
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
    }
}