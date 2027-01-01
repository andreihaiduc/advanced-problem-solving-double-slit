using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Double_Slit_Experiment
{
    /// Draws the experiment: the waves or the photons, the barrier and the screen.
    public class SimulationRenderer
    {
        WaveSimulation simulation;
        ParticleSimulation particles;

        Color color;                    // color of the light
        int[] colors = new int[256];    // table: brightness 0..255 -> color
        int[] pixels;
        Bitmap bitmap;
        int backColor;                  // background color of the panel
        bool particleMode;              // false = waves, true = photons

        /// @param simulation the waves
        /// @param particles the photons
        public SimulationRenderer(WaveSimulation simulation, ParticleSimulation particles)
        {
            this.simulation = simulation;
            this.particles = particles;
        }

        /// Changes the color of the light and rebuilds the color table:
        /// 0 = black, 128 = zero field, 255 = maximum.
        /// @param newColor the new color
        public void SetColor(Color newColor)
        {
            color = newColor;
            for (int i = 0; i < 256; i++)
            {
                double t = i / 255.0;
                double f = 0.03 + 0.97 * t * Maths.Sqrt(Maths.Sqrt(t));   // ~ t^1.25
                Color col = Color.FromArgb((int)(color.R * f), (int)(color.G * f), (int)(color.B * f));
                colors[i] = col.ToArgb();
            }
        }

        /// Prepares an image with the size of the panel.
        /// @param width the width, in pixels
        /// @param height the height, in pixels
        /// @param background the color around the glass
        public void Resize(int width, int height, Color background)
        {
            if (bitmap != null)
            {
                bitmap.Dispose();
            }
            bitmap = new Bitmap(width, height, PixelFormat.Format32bppRgb);
            pixels = new int[width * height];
            backColor = background.ToArgb();
        }

        /// Draws the experiment for the current moment.
        /// @param target where to draw
        /// @param showParticles false = waves, true = photons
        public void Draw(Graphics target, bool showParticles)
        {
            if (bitmap == null)
            {
                return;     // the size is not known yet
            }

            // while the waves are being recomputed, the last image stays on the panel
            if (!simulation.Busy)
            {
                particleMode = showParticles;
                RenderFrame();

                // the barrier, the photons and the glass are drawn over the pixels
                Graphics g = Graphics.FromImage(bitmap);
                DrawBarrier(g);
                if (particleMode)
                {
                    DrawPhotons(g);
                }
                DrawGlass(g);
                g.Dispose();
            }

            target.DrawImageUnscaled(bitmap, 0, 0);
        }

        /// One piece of wall above each slit and one piece after the last slit.
        /// @param g where to draw
        void DrawBarrier(Graphics g)
        {
            SolidBrush brush = new SolidBrush(Color.FromArgb(243, 217, 155));
            int wallTop = 0;
            for (int n = 0; n < simulation.SlitCount; n++)
            {
                int slitTop = simulation.SlitCenter[n] - simulation.SlitWidth / 2;
                g.FillRectangle(brush, simulation.BarrierX, wallTop, WaveSimulation.BarrierWidth, slitTop - wallTop);
                wallTop = slitTop + simulation.SlitWidth;
            }
            g.FillRectangle(brush, simulation.BarrierX, wallTop, WaveSimulation.BarrierWidth, simulation.Height - wallTop);
            brush.Dispose();
        }

        /// The photons that are flying.
        /// @param g where to draw
        void DrawPhotons(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;      // round photons
            SolidBrush glow = new SolidBrush(Color.FromArgb(70, color));
            SolidBrush body = new SolidBrush(color);
            for (int i = 0; i < particles.Flying.Count; i++)
            {
                Photon p = particles.Flying[i];
                float x = (float)p.X;
                float y = (float)p.Y;
                g.FillEllipse(glow, x - 7, y - 7, 14, 14);
                g.FillEllipse(body, x - 4, y - 4, 8, 8);
                g.FillEllipse(Brushes.White, x - 1.5f, y - 1.5f, 3, 3);
            }
            glow.Dispose();
            body.Dispose();
        }

        /// Outline of the screen (glass seen slightly from the side).
        /// @param g where to draw
        void DrawGlass(Graphics g)
        {
            int w = simulation.Width;
            int h = simulation.Height;
            int screenX = simulation.ScreenX;

            int top = (int)(h * 0.06);
            Point[] glass = new Point[4];
            glass[0] = new Point(screenX, 0);
            glass[1] = new Point(w - 1, top);
            glass[2] = new Point(w - 1, h - 1 - top);
            glass[3] = new Point(screenX, h - 1);
            Pen pen = new Pen(Color.FromArgb(150, 255, 255, 255), 2);
            g.DrawPolygon(pen, glass);
            pen.Dispose();
        }

        /// Turns the light computed by the simulation into an image.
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
            int dot = color.ToArgb();
            for (int i = 0; i < particles.HitY.Count; i++)
            {
                double t = particles.HitX[i] / (double)WaveSimulation.ScreenWidth;
                double scale = 1 - 0.12 * t;        // the same perspective as in ScreenPixel
                int x = simulation.ScreenX + particles.HitX[i];
                int y = (int)(h / 2 + (particles.HitY[i] - h / 2) * scale);
                if (x < w - 1 && y < h - 1)
                {
                    pixels[y * w + x] = dot;
                    pixels[y * w + x + 1] = dot;
                    pixels[(y + 1) * w + x] = dot;
                    pixels[(y + 1) * w + x + 1] = dot;
                }
            }
        }

        /// Colors one row of pixels.
        /// @param y the row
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

        /// Color of a pixel on the screen. The screen is drawn tilted:
        /// towards the right it gets shorter and darker, like a glass seen from the side.
        /// @param x the column
        /// @param y the row
        /// @return the color, as a number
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
            Color col = Color.FromArgb((int)(color.R * f), (int)(color.G * f), (int)(color.B * f));
            return col.ToArgb();
        }
    }
}