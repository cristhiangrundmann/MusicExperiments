namespace MusicExperiments.Synthesizers.Shepard
{
    /// <summary>
    /// Oscillator for a simple (shepard tone)-like note, using multiple sine waves.
    /// </summary>
    public class ShepardOscillator : IOscillator
    {
        public ShepardOscillator(double frequency, int numOscillatorsAbove, int numOscillatorsBelow, double spread, double averagePeakAmplitudeFrequency)
        {
            List<SineWaveOscillator> oscillators = [];
            this.Oscillators = oscillators;
            this.BaseFrequency = frequency;
            this.NumOscillatorsAbove = numOscillatorsAbove;
            this.NumOscillatorsBelow = numOscillatorsBelow;
            this.Spread = spread;
            this.AveragePeakAmplitudeFrequency = averagePeakAmplitudeFrequency;

            for (int i = -numOscillatorsBelow; i <= numOscillatorsAbove; i++)
            {
                double octaveFrequency = this.BaseFrequency * MathF.Pow(2, i);
                double index = Math.Log(octaveFrequency / averagePeakAmplitudeFrequency, 2);
                double peakAmplitudeIndex = Math.Sin(Math.PI * 2 * index) / 2;
                double dist = index - peakAmplitudeIndex;

                SineWaveOscillator sineWaveOscillator = new()
                {
                    Frequency = octaveFrequency,
                    Amplitude = Math.Exp(-dist * dist / spread), // bell curve for amplitude, centered around peakAmplitudeIndex
                };

                oscillators.Add(sineWaveOscillator);
            }
        }

        public double BaseFrequency { get; }

        /// <summary>
        /// Gets the number of octaves to add above the base frequency.
        /// </summary>
        public int NumOscillatorsAbove { get; }

        /// <summary>
        /// Gets the number of octaves to add below the base frequency.
        /// </summary>
        public int NumOscillatorsBelow { get; }

        /// <summary>
        /// Gets the bell distribution spread.
        /// </summary>
        public double Spread { get; }

        /// <summary>
        /// Gets the average peak amplitude frequency.
        /// Each pitch-class or frequency has its own peak frequency that is used for the bell distribution of the octave amplitudes.
        /// This number is the general center of the peaks.
        /// </summary>
        public double AveragePeakAmplitudeFrequency { get; }

        /// <summary>
        /// Gets or sets the desired amplitude, which smoothly sets <see cref="ActualAmplitude"/> according to <see cref="AmplitudeFadeStrength"/>.
        /// </summary>
        public double DesiredAmplitude { get; set; }

        public double ActualAmplitude { get; private set; }

        public double AmplitudeFadeStrength { get; set; } = 10.0;

        public IEnumerable<SineWaveOscillator> Oscillators { get; }

        public double Value { get; private set; }

        public void Advance(double delta)
        {
            double sum = 0;

            this.ActualAmplitude += delta * this.AmplitudeFadeStrength * (this.DesiredAmplitude - this.ActualAmplitude);

            foreach (SineWaveOscillator sineWaveOscillator in this.Oscillators)
            {
                sineWaveOscillator.Advance(delta);
                sum += sineWaveOscillator.Value * this.ActualAmplitude;
            }

            this.Value = sum;
        }
    }
}
