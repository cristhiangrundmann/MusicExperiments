namespace MusicExperiments.AvaloniaUIDemo.ViewModels
{
    using ReactiveUI;

    public class CircleOfFifthsViewModel : ReactiveObject
    {
        private bool circleRemap;
        private int circleTransposition;

        public CircleOfFifthsViewModel(MainViewModel parent)
        {
            this.Parent = parent;
        }

        public MainViewModel Parent { get; }

        public bool CircleRemap { get => this.circleRemap; set => this.RaiseAndSetIfChanged(ref this.circleRemap, value); }

        public int CircleTransposition { get => this.circleTransposition; set => this.RaiseAndSetIfChanged(ref this.circleTransposition, value); }
    }
}
