using System;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace Double_Slit_Experiment
{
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

        string lastError = "";                              // the last error message shown to the user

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
            waveColor = LightColor.FromWavelength(trackBar2.Value);
            label2.Text = "Wavelength: " + trackBar2.Value + " nm";

            renderer.SetColor(waveColor);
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
                renderer.SetColor(waveColor);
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
            waveColor = LightColor.FromWavelength(trackBar2.Value);
            renderer.SetColor(waveColor);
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

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            graph.Draw(e.Graphics, panel2.ClientSize.Width, panel2.ClientSize.Height, waveColor, particleMode);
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
    }
}