namespace MusicExperiments.Synthesizers.Shepard
{
    using MusicExperiments.Synthesizers;
    using MusicExperiments.Synthesizers.NoteProviders;
    using NAudio.Wave;

    public sealed class ShepardSynth : FloatWaveProvider, IDisposable
    {
        private readonly WasapiOut output;

        private readonly Dictionary<int, ShepardOscillator> tonesByPitch = [];

        private List<int> lastPitches = [];

        public ShepardSynth(int sampleRate, int channels, int latency)
            : base(sampleRate, channels)
        {
            this.output = new(NAudio.CoreAudioApi.AudioClientShareMode.Shared, latency);
            this.output.Init(this);
        }

        public INoteProvider NoteProvider { get; set; } = new EmptyNoteProvider();

        public double Amplitude { get; set; } = 0.05f;

        public double PeakAmplitudeFrequency { get; set; } = NoteUtils.GetFrequency(72 + 12);

        public int NumOscillatorsAbove { get; set; } = 2;

        public int NumOscillatorsBelow { get; set; } = 2;

        public double Spread { get; set; } = 6.25f;

        public void Play()
        {
            this.output.Play();
        }

        public void Stop()
        {
            this.output.Stop();
        }

        public void ProcessInputs()
        {
            List<int> pitches = [.. this.NoteProvider.GetActiveNotes()];

            foreach (int pitch in pitches)
            {
                if (!this.lastPitches.Contains(pitch))
                {
                    if (this.tonesByPitch.TryGetValue(pitch, out ShepardOscillator? shepardOscillator))
                    {
                        shepardOscillator.DesiredAmplitude = 1;
                    }
                    else
                    {
                        this.tonesByPitch.Add(pitch, new ShepardOscillator(NoteUtils.GetFrequency(pitch), this.NumOscillatorsAbove, this.NumOscillatorsBelow, this.Spread, this.PeakAmplitudeFrequency) { DesiredAmplitude = 1 });
                    }
                }
            }

            foreach (int pitch in this.lastPitches)
            {
                if (!pitches.Contains(pitch))
                {
                    if (this.tonesByPitch.TryGetValue(pitch, out ShepardOscillator? shepardOscillator))
                    {
                        shepardOscillator.DesiredAmplitude = 0;
                    }
                }
            }

            this.lastPitches = pitches;

            foreach ((int pitch, ShepardOscillator shepardOscillator) in this.tonesByPitch.ToArray() /* Avoid iterator invalidation */)
            {
                if (shepardOscillator.ActualAmplitude < 0.01f && shepardOscillator.DesiredAmplitude == 0)
                {
                    this.tonesByPitch.Remove(pitch);
                }
            }
        }

        public override int Read(float[] buffer, int offset, int sampleCount)
        {
            this.ProcessInputs();

            double step = 1.0 / this.WaveFormat.SampleRate;

            int channels = this.WaveFormat.Channels;

            int samplesPerChannel = sampleCount / channels;

            for (int i = 0; i < samplesPerChannel; i++)
            {
                double sum = 0;

                foreach (ShepardOscillator shepardOscillator in this.tonesByPitch.Values)
                {
                    shepardOscillator.Advance(step);
                    sum += shepardOscillator.Value;
                }

                float value = (float)(sum * this.Amplitude);

                for (int ch = 0; ch < channels; ch++)
                {
                    buffer[offset + (i * channels) + ch] = value;
                }
            }

            return sampleCount;
        }

        public void Dispose()
        {
            this.output.Dispose();
        }
    }
}
