namespace MusicExperiments.Synthesizers
{
    /// <summary>
    /// Oscillator for a simple sine wave.
    /// </summary>
    public class SineWaveOscillator : IOscillator
    {
        private double synthPhase;

        private double synthAmplitude;

        public double Frequency { get; set; }

        public double Amplitude { get; set; }

        public double AmplitudeFadeStrength { get; set; } = 10.0;

        public double Value { get; private set; }

        public void Advance(double delta)
        {
            this.Value = Math.Sin(this.synthPhase * Math.PI * 2) * this.synthAmplitude;

            this.synthPhase += delta * this.Frequency;
            this.synthPhase -= Math.Floor(this.synthPhase);

            this.synthAmplitude += delta * this.AmplitudeFadeStrength * (this.Amplitude - this.synthAmplitude);
        }
    }
}
