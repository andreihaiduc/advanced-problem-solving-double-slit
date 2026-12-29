using System.Drawing;
using System.Drawing.Drawing2D;

namespace Double_Slit_Experiment
{
    // Draws the intensity graph from the right side of the window.
    public class GraphRenderer
    {
        WaveSimulation simulation;
        ParticleSimulation particles;

        public GraphRenderer(WaveSimulation simulation, ParticleSimulation particles)
        {
            this.simulation = simulation;
            this.particles = particles;
        }

        // Draws the light intensity on the screen as a graph.
        // Each row of the screen is one point: more light = further to the right.
        // gw and gh are the width and the height of the graph.
        public void Draw(Graphics g, int gw, int gh, Color color, bool particleMode)
        {
            float[] screenLight = simulation.ScreenLight;
            int h = simulation.Height;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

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
            centerPen.DashStyle = DashStyle.Dash;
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
                    DrawPhotonGraph(g, small, left, plotW, gh, color);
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
            SolidBrush fill = new SolidBrush(Color.FromArgb(90, color));
            g.FillPolygon(fill, area);
            fill.Dispose();

            // the curve line
            Pen curvePen = new Pen(Color.FromArgb(40, 40, 40), 2);
            g.DrawLines(curvePen, curve);
            curvePen.Dispose();

            small.Dispose();
        }

        // Bars = photons counted on the screen, line = what the wave predicts.
        void DrawPhotonGraph(Graphics g, Font small, int left, int plotW, int gh, Color color)
        {
            int h = simulation.Height;
            double full = 0.75 * plotW;     // length of the longest predicted bar

            SolidBrush barBrush = new SolidBrush(Color.FromArgb(140, color));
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
    }
}