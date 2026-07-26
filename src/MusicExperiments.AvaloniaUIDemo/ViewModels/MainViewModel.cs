namespace MusicExperiments.AvaloniaUIDemo.ViewModels
{
    using MusicExperiments.Synthesizers.NoteProviders;
    using ReactiveUI;

    public class MainViewModel : ReactiveObject
    {
        public MainViewModel()
        {
            this.Keyboard = new(this);
            this.ShepardSynth = new(this);
            this.CircleOfFifths = new(this);
        }

        public KeyboardViewModel Keyboard { get; }

        public CircleOfFifthsViewModel CircleOfFifths { get; }

        public ShepardSynthViewModel ShepardSynth { get; }

        public INoteProvider NoteProvider { get; set; } = new EmptyNoteProvider();
    }
}
