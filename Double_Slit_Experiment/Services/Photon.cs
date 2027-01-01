namespace Double_Slit_Experiment
{
    /// One photon that flies from the generator to the screen.
    public class Photon
    {
        public double X;        // where it is now
        public double Y;
        public int SlitY;       // the row where it passes through the slit
        public int TargetY;     // the row where it will hit the screen
    }
}