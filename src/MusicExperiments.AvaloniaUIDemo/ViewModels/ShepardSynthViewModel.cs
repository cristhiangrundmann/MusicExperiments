namespace MusicExperiments.AvaloniaUIDemo.ViewModels
{
    using System.Reactive;
    using MusicExperiments.Synthesizers;
    using MusicExperiments.Synthesizers.NoteProviders;
    using MusicExperiments.Synthesizers.Shepard;
    using ReactiveUI;

    public class ShepardSynthViewModel : ReactiveObject
    {
        private int sampleRate = 44100;
        private int numChannels = 2;
        private int delay = 50;
        private double spread = 3.0;
        private int averagePeakNoteIndex = 72;
        private double amplitude = 0.05;
        private int numOscillatorsAbove = 3;
        private int numOscillatorsBelow = 3;

        public ShepardSynthViewModel(MainViewModel parent)
        {
            this.CreateSynth = ReactiveCommand.Create(this.CreateSynthExecute);
            this.Parent = parent;
        }

        public IReactiveCommand<Unit, Unit> CreateSynth { get; }

        public ShepardSynth? ShepardSynth { get; private set; }

        public int SampleRate
        {
            get => this.sampleRate;
            set
            {
                value = Math.Clamp(value, 1000, 1000000);
                this.RaiseAndSetIfChanged(ref this.sampleRate, value);
            }
        }

        public int NumChannels
        {
            get => this.numChannels;
            set
            {
                value = Math.Clamp(value, 1, 128);
                this.RaiseAndSetIfChanged(ref this.numChannels, value);
            }
        }

        public int Delay
        {
            get => this.delay;
            set
            {
                value = Math.Clamp(value, 0, 3000);
                this.RaiseAndSetIfChanged(ref this.delay, value);
            }
        }

        public double Spread
        {
            get => this.spread;
            set
            {
                value = Math.Clamp(value, 0, 30);
                this.RaiseAndSetIfChanged(ref this.spread, value);
                this.ShepardSynth?.Spread = value;
            }
        }

        public int AveragePeakNoteIndex
        {
            get => this.averagePeakNoteIndex;
            set
            {
                this.RaiseAndSetIfChanged(ref this.averagePeakNoteIndex, value);
                this.ShepardSynth?.PeakAmplitudeFrequency = NoteUtils.GetFrequency(value);
            }
        }

        public double Amplitude
        {
            get => this.amplitude;
            set
            {
                // Hearing safe guard
                value = Math.Clamp(value, 0.0, 0.3);

                this.RaiseAndSetIfChanged(ref this.amplitude, value);
                this.ShepardSynth?.Amplitude = value;
            }
        }

        public int NumOscillatorsAbove
        {
            get => this.numOscillatorsAbove;
            set
            {
                value = Math.Clamp(value, 0, 4);
                this.RaiseAndSetIfChanged(ref this.numOscillatorsAbove, value);
                this.ShepardSynth?.NumOscillatorsAbove = value;
            }
        }

        public int NumOscillatorsBelow
        {
            get => this.numOscillatorsBelow;
            set
            {
                value = Math.Clamp(value, 0, 4);
                this.RaiseAndSetIfChanged(ref this.numOscillatorsBelow, value);
                this.ShepardSynth?.NumOscillatorsBelow = value;
            }
        }

        public MainViewModel Parent { get; }

        private void CreateSynthExecute()
        {
            this.ShepardSynth?.Dispose();

#pragma warning disable CA1031 // Do not catch general exception types
            try
            {
                this.ShepardSynth = new(this.sampleRate, this.numChannels, this.delay)
                {
                    Spread = this.Spread,
                    PeakAmplitudeFrequency = NoteUtils.GetFrequency(this.AveragePeakNoteIndex),
                    Amplitude = this.Amplitude,
                    NumOscillatorsAbove = this.NumOscillatorsAbove,
                    NumOscillatorsBelow = this.NumOscillatorsBelow,
                    NoteProvider = new FuncNoteProvider(() => this.Parent.NoteProvider.GetActiveNotes()),
                };

                this.ShepardSynth.Play();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
#pragma warning restore CA1031 // Do not catch general exception types
        }
    }
}
