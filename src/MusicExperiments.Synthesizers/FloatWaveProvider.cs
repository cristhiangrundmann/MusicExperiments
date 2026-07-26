namespace MusicExperiments.Synthesizers
{
    using NAudio.Wave;

    /// <summary>
    /// Provides an audio wave using floats instead of integers.
    /// </summary>
    /// <remarks>
    /// This code comes from <see cref="https://github.com/BertyBasset/C-Analog-Synthesiser"/>.
    /// </remarks>
    public abstract class FloatWaveProvider : IWaveProvider
    {
        private readonly WaveFormat waveFormat;

        protected FloatWaveProvider(int sampleRate, int channels)
        {
            this.waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(sampleRate, channels);
        }

        public WaveFormat WaveFormat => this.waveFormat;

        public int Read(byte[] buffer, int offset, int count)
        {
            WaveBuffer waveBuffer = new(buffer);

            int samplesRequired = count / 4;
            int samplesRead = this.Read(waveBuffer.FloatBuffer, offset / 4, samplesRequired);
            return samplesRead * 4;
        }

        public abstract int Read(float[] buffer, int offset, int sampleCount);
    }
}
