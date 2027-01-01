using System;
using System.Threading.Tasks;

namespace Double_Slit_Experiment
{
    /// The business logic: computes the light waves. It knows nothing about panels, buttons or colors.
    public class WaveSimulation
    {
        public const int BarrierWidth = 8;      // barrier thickness
        public const int ScreenWidth = 60;      // width of the screen (glass) on the right
        const int SourcesPerSlit = 8;           // number of Huygens sources per slit

        // ---- parameters (in pixels) ----
        public int Lambda { get; private set; }         // wavelength
        public int SlitCount { get; private set; }      // number of slits
        public int SlitWidth { get; private set; }      // width of one slit
        public int SlitDistance { get; private set; }   // distance between the centers of two slits
        double speed;                                   // periods per second
        public double Speed
        {
            get
            {
                return speed;
            }
            set
            {
                Validation.Check("Speed", value, Validation.MinSpeed, Validation.MaxSpeed);
                speed = value;
            }
        }

        // ---- results, read by the interface ----
        public int Width { get; private set; }
        public int Height { get; private set; }
        public int BarrierX { get; private set; }       // where the barrier starts
        public int ScreenX { get; private set; }        // where the screen starts
        public int[] SlitCenter { get; private set; }   // the row of the center of each slit
        public int[] Brightness { get; private set; }   // brightness of each pixel, 0..255
        public float[] ScreenLight { get; private set; } // light on each row of the screen, 0..1

        public double[] Pattern { get; private set; }

        public int BrightFringes { get; private set; }  // how many bright fringes are on the screen

        public bool Busy { get; private set; }

        // ---- internal values ----
        double phase = 0;               // how far the wave has advanced, in radians
        float[][] re, im, dist;         // the wave coming out of each slit
        float[] planeCos, planeSin;     // cos(k*x) and sin(k*x) for the plane wave
        float screenMax;                // maximum possible light on the screen
        int currentSlit;                // slit currently computed in ComputeSlitRow
        double k;                       // 2 * PI / Lambda
        double front;                   // how far the light has reached (pixels)
        float cosPhase, sinPhase;
        int x0;                         // first column after the barrier

        /// Starts with the default parameters.
        public WaveSimulation()
        {
            Lambda = 26;
            SlitCount = 2;
            SlitWidth = 40;
            SlitDistance = 140;
            Speed = 1.3;
        }

        /// Changes the size of the simulated area.
        /// @param width the width, in pixels
        /// @param height the height, in pixels
        public void SetSize(int width, int height)
        {
            Validation.Check("Panel width", width, Validation.MinWidth, Validation.MaxSize);
            Validation.Check("Panel height", height, Validation.MinHeight, Validation.MaxSize);
            Width = width;
            Height = height;
            Prepare();
        }

        /// Changes the wavelength and keeps the light front in the same place.
        /// @param lambda the wavelength, in pixels
        public void SetWavelength(int lambda)
        {
            Validation.Check("Wavelength in pixels", lambda, Validation.MinLambda, Validation.MaxLambda);
            double oldFront = phase * Lambda / (2 * Maths.PI);
            Lambda = lambda;
            phase = oldFront * 2 * Maths.PI / Lambda;
            Prepare();
        }

        /// Changes the slits.
        /// @param count the number of slits
        /// @param width the width of one slit, in pixels
        /// @param distance the distance between the centers of two slits, in pixels
        public void SetSlits(int count, int width, int distance)
        {
            Validation.Check("Number of slits", count, Validation.MinSlits, Validation.MaxSlits);
            Validation.Check("Slit width", width, Validation.MinSlitWidth, Validation.MaxSlitWidth);
            Validation.Check("Slit distance", distance, Validation.MinSlitDistance, Validation.MaxSlitDistance);
            SlitCount = count;
            SlitWidth = width;
            SlitDistance = distance;
            Prepare();
        }

        /// Moves the light forward.
        /// @param seconds the time that passed
        public void Advance(double seconds)
        {
            Validation.Check("Time step", seconds, 0, Validation.MaxTimeStep);
            phase = phase + 2 * Maths.PI * Speed * seconds;
        }

        /// Starts the light again from the generator.
        public void Reset()
        {
            phase = 0;
        }

        /// Distance from the slits to the screen (L).
        /// @return the distance, in pixels
        public int DistanceToScreen()
        {
            return ScreenX - x0;
        }

        /// Fringe spacing: dy = lambda * L / d.
        /// @return the distance between two bright fringes, in pixels
        public double FringeSpacing()
        {
            return (double)Lambda * DistanceToScreen() / SlitDistance;
        }

        /// Computes everything that does not depend on time.
        void Prepare()
        {
            if (Width == 0 || Height == 0)
            {
                return;     // the size is not known yet
            }

            Busy = true;

            BarrierX = Width * 2 / 5;
            ScreenX = Width - ScreenWidth;
            x0 = BarrierX + BarrierWidth;
            k = 2 * Maths.PI / Lambda;
            if (ScreenLight == null || ScreenLight.Length != Height || Brightness.Length != Width * Height)
            {
                Brightness = new int[Width * Height];
                ScreenLight = new float[Height];
            }

            // the slits are placed symmetrically around the middle
            SlitCenter = new int[SlitCount];
            int firstCenter = Height / 2 - (SlitCount - 1) * SlitDistance / 2;
            for (int n = 0; n < SlitCount; n++)
            {
                SlitCenter[n] = firstCenter + n * SlitDistance;
            }

            // plane wave in front of the barrier
            planeCos = new float[Width];
            planeSin = new float[Width];
            for (int x = 0; x < Width; x++)
            {
                planeCos[x] = (float)Maths.Cos(k * x);
                planeSin[x] = (float)Maths.Sin(k * x);
            }

            // the wave of each slit
            re = new float[SlitCount][];
            im = new float[SlitCount][];
            dist = new float[SlitCount][];
            for (int n = 0; n < SlitCount; n++)
            {
                re[n] = new float[Width * Height];
                im[n] = new float[Width * Height];
                dist[n] = new float[Width * Height];
                currentSlit = n;
                Parallel.For(0, Height, ComputeSlitRow);   // each row on a different core
            }

            MeasureScreen();
            Busy = false;
        }

        /// Computes one row of the wave behind the current slit (Huygens' principle).
        /// @param y the row
        void ComputeSlitRow(int y)
        {
            int center = SlitCenter[currentSlit];
            for (int x = x0; x < Width; x++)
            {
                double dx = x - x0 + 0.5;
                Complex sum = new Complex(0, 0);
                for (int s = 0; s < SourcesPerSlit; s++)
                {
                    double sy = center - SlitWidth / 2.0 + (s + 0.5) * SlitWidth / SourcesPerSlit;
                    double dy = y + 0.5 - sy;
                    double r = Maths.Sqrt(dx * dx + dy * dy);
                    double amp = (1 + dx / r) / 2 * Maths.Sqrt(Lambda / (r + Lambda)); // weakens with distance and angle
                    double ph = k * (x0 + r);
                    sum = sum + Complex.FromPolar(amp, ph);     // circular wave: amp * e^(i*ph)
                }
                Complex average = sum / SourcesPerSlit;
                int i = y * Width + x;
                re[currentSlit][i] = (float)average.Re;
                im[currentSlit][i] = (float)average.Im;

                double outside = Maths.Abs(y + 0.5 - center) - SlitWidth / 2.0;
                if (outside < 0)
                {
                    outside = 0;
                }
                dist[currentSlit][i] = (float)(x0 + Maths.Sqrt(dx * dx + outside * outside));
            }
        }

        /// Finds the maximum light on the screen and counts the bright fringes.
        void MeasureScreen()
        {
            double[] light = new double[Height];
            screenMax = 0.0001f;
            for (int y = 0; y < Height; y++)
            {
                int i = y * Width + ScreenX - 1;
                Complex z = new Complex(0, 0);
                for (int n = 0; n < SlitCount; n++)
                {
                    z = z + new Complex(re[n][i], im[n][i]);
                }
                light[y] = z.MagnitudeSquared();
                if (light[y] > screenMax)
                {
                    screenMax = (float)light[y];
                }
            }

            // the same light, between 0 and 1: the chance that a photon lands on each row
            double[] pattern = new double[Height];
            for (int y = 0; y < Height; y++)
            {
                pattern[y] = light[y] / screenMax;
            }
            Pattern = pattern;



            // a bright fringe = a peak with at least 10% of the maximum light
            BrightFringes = 0;
            for (int y = 1; y < Height - 1; y++)
            {
                if (light[y] > light[y - 1] && light[y] >= light[y + 1] && light[y] > 0.1 * screenMax)
                {
                    BrightFringes++;
                }
            }
        }

        /// Computes the light for the current moment: ScreenLight and Brightness.
        public void ComputeFrame()
        {
            if (ScreenLight == null)
            {
                throw new InvalidOperationException("The size of the panel was not set.");
            }

            front = phase / k;
            cosPhase = (float)Maths.Cos(phase);
            sinPhase = (float)Maths.Sin(phase);

            // 1) the light on the screen: sum of the waves from all the slits, intensity = |z|^2
            for (int y = 0; y < Height; y++)
            {
                int i = y * Width + ScreenX - 1;
                Complex z = new Complex(0, 0);
                for (int n = 0; n < SlitCount; n++)
                {
                    z = z + Front(front - dist[n][i]) * new Complex(re[n][i], im[n][i]);
                }
                ScreenLight[y] = (float)Maths.Min(z.MagnitudeSquared() / screenMax, 1);
            }

            // 2) the waves, in parallel by rows
            Parallel.For(0, Height, ComputeWaveRow);
        }

        /// Computes the brightness for one row of pixels.
        /// @param y the row
        void ComputeWaveRow(int y)
        {
            for (int x = 0; x < ScreenX; x++)
            {
                int i = y * Width + x;
                double lit = 0;     // 0 = the light has not arrived here, 1 = it has
                double wave = 0;    // the height of the wave

                if (x < x0)
                {
                    // before the barrier: plane wave (vertical lines)
                    lit = Front(front - x);
                    wave = lit * (planeCos[x] * cosPhase + planeSin[x] * sinPhase);   // = cos(k*x - phase)
                }
                else
                {
                    // after the barrier: sum of the waves from all the slits (interference)
                    for (int n = 0; n < SlitCount; n++)
                    {
                        double f = Front(front - dist[n][i]);
                        lit = Maths.Max(lit, f);
                        wave = wave + f * (re[n][i] * cosPhase + im[n][i] * sinPhase);
                    }
                }

                int value = (int)(0.5 * (lit + wave) * 255);
                if (value < 0)
                {
                    value = 0;
                }
                if (value > 255)
                {
                    value = 255;
                }
                Brightness[i] = value;
            }
        }

        /// Shows if the light has arrived, with a smooth transition over one wavelength.
        /// @param d how far the light has passed the point, in pixels
        /// @return 0 = the light has not arrived yet, 1 = it has
        double Front(double d)
        {
            double t = d / Lambda;
            if (t < 0)
            {
                t = 0;
            }
            if (t > 1)
            {
                t = 1;
            }
            return t * t * (3 - 2 * t);
        }
    }
}