namespace MusicExperiments.AvaloniaUIDemo.ViewModels
{
    using System.Reactive;
    using MusicExperiments.Synthesizers;
    using MusicExperiments.Synthesizers.NoteProviders;
    using ReactiveUI;

    public class KeyboardViewModel : ReactiveObject
    {
        private int deviceNum;
        private int firstNoteIndex = 36;
        private int numKeys = 49;

        public KeyboardViewModel(MainViewModel parent)
        {
            this.ConnectMidiController = ReactiveCommand.Create(this.ConnectMidiControllerExecute);
            this.Parent = parent;
        }

        public int DeviceNum { get => this.deviceNum; set => this.RaiseAndSetIfChanged(ref this.deviceNum, value); }

        public int FirstNoteIndex { get => this.firstNoteIndex; set => this.RaiseAndSetIfChanged(ref this.firstNoteIndex, value); }

        public int NumKeys { get => this.numKeys; set => this.RaiseAndSetIfChanged(ref this.numKeys, value); }

        public IReactiveCommand<Unit, Unit> ConnectMidiController { get; }

        public SimpleMidiController? SimpleMidiController { get; private set; }

        public MainViewModel Parent { get; }

        private void ConnectMidiControllerExecute()
        {
            this.SimpleMidiController?.Dispose();

#pragma warning disable CA1031 // Do not catch general exception types
            try
            {
                this.SimpleMidiController = new(this.DeviceNum);
                this.Parent.NoteProvider = new FuncNoteProvider(() =>
                {
                    if (this.Parent.CircleOfFifths.CircleRemap)
                    {
                        int i = this.Parent.ShepardSynth.AveragePeakNoteIndex;
                        return this.SimpleMidiController.GetActiveNotes().Select(x => NoteUtils.CircleOfFifthsRemap(x, i / 12 * 12));
                    }
                    else
                    {
                        return this.SimpleMidiController.GetActiveNotes();
                    }
                });
                this.SimpleMidiController.Start();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
#pragma warning restore CA1031 // Do not catch general exception types
        }
    }
}
