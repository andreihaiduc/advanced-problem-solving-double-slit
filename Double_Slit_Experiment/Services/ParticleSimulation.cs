using System;
using System.Collections.Generic;

namespace Double_Slit_Experiment
{
    /// The business logic for the particle mode: photons sent one by one.
    /// Where a photon lands is random, but the chance of each row is given by the wave.
    public class ParticleSimulation
    {
        public const int MaxPhotons = 3000;     // the experiment stops after this many photons
        public const int BinSize = 8;           // rows of the screen counted together, for the graph
        const double PhotonSpeed = 600;         // pixels per second

        WaveSimulation waves;
        RandomGenerator random;
        double waiting = 0;                     // part of the next photon, between two frames
        int sent = 0;                           // photons sent until now

        public List<Photon> Flying { get; private set; }    // photons that did not reach the screen yet
        public List<int> HitX { get; private set; }         // where each photon hit the screen:
        public List<int> HitY { get; private set; }         // column on the screen and row
        public int[] Bins { get; private set; }             // how many photons hit each group of rows


        /// Prepares the experiment.
        /// @param waves the wave simulation that gives the chance of each row
        /// @param seed the start of the random numbers
        public ParticleSimulation(WaveSimulation waves, int seed)
        {
            if (waves == null)
            {
                throw new ArgumentNullException("waves");
            }
            this.waves = waves;
            random = new RandomGenerator(seed);
            Reset();
        }

        /// Removes all the photons and starts again.
        public void Reset()
        {
            waiting = 0;
            sent = 0;
            Flying = new List<Photon>();
            HitX = new List<int>();
            HitY = new List<int>();
            Bins = new int[waves.Height / BinSize + 1];
        }

        /// How many photons leave the generator in one second.
        /// @return the number of photons
        public double PhotonsPerSecond()
        {
            return 40 * waves.Speed;
        }

        /// Sends new photons and moves the ones that are flying.
        /// @param seconds the time that passed
        public void Advance(double seconds)
        {
            Validation.Check("Time step", seconds, 0, Validation.MaxTimeStep);
            if (waves.Pattern == null)
            {
                return;     // the waves were not computed yet
            }

            waiting = waiting + PhotonsPerSecond() * seconds;
            while (waiting >= 1)
            {
                waiting = waiting - 1;
                if (sent < MaxPhotons)
                {
                    SendPhoton();
                }
            }

            // from the last one to the first one, because we remove from the list
            for (int i = Flying.Count - 1; i >= 0; i--)
            {
                Photon p = Flying[i];
                MovePhoton(p, PhotonSpeed * seconds);
                if (p.X >= waves.ScreenX)
                {
                    HitX.Add((int)(random.Next() * WaveSimulation.ScreenWidth));
                    HitY.Add(p.TargetY);
                    Bins[p.TargetY / BinSize]++;
                    Flying.RemoveAt(i);
                }
            }
        }

        /// Creates a photon at the generator.
        void SendPhoton()
        {
            int slit = (int)(random.Next() * waves.SlitCount);
            int slitTop = waves.SlitCenter[slit] - waves.SlitWidth / 2;

            Photon p = new Photon();
            p.SlitY = slitTop + (int)(random.Next() * waves.SlitWidth);
            p.TargetY = ChooseRow();
            p.X = 0;
            p.Y = p.SlitY;
            Flying.Add(p);
            sent++;
        }

        /// Chooses the row where the photon lands.
        /// We try random rows; a row with more light is accepted more often.
        /// @return the row
        int ChooseRow()
        {
            int y = (int)(random.Next() * waves.Height);
            while (random.Next() >= waves.Pattern[y])
            {
                y = (int)(random.Next() * waves.Height);
            }
            return y;
        }

        /// Moves a photon to the right: straight to the slit, then towards its row on the screen.
        /// @param p the photon
        /// @param distance how far it moves, in pixels
        void MovePhoton(Photon p, double distance)
        {
            p.X = p.X + distance;
            double start = waves.BarrierX + WaveSimulation.BarrierWidth;
            if (p.X > start)
            {
                double t = (p.X - start) / (waves.ScreenX - start);     // 0 = at the slit, 1 = at the screen
                p.Y = p.SlitY + (p.TargetY - p.SlitY) * t;
            }
        }

        /// Length of a bar in the graph.
        /// @param bin the number of the bar
        /// @return 1 = as many photons as the wave predicts for the brightest row
        public double BarLength(int bin)
        {
            if (waves.Pattern == null)
            {
                throw new InvalidOperationException("The size of the panel was not set.");
            }
            Validation.Check("Bar number", bin, 0, Bins.Length - 1);

            double sum = 0;
            for (int y = 0; y < waves.Height; y++)
            {
                sum = sum + waves.Pattern[y];
            }
            double expected = HitY.Count * BinSize / sum;   // photons expected in the brightest bin

            // at the beginning there are too few photons to compare, so the bars start small
            expected = Maths.Max(expected, 5);
            return Bins[bin] / expected;
        }
    }
}