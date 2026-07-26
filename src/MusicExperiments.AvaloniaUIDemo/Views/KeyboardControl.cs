namespace MusicExperiments.AvaloniaUIDemo.Views
{
    using Avalonia.Controls;
    using Avalonia.Media;
    using MusicExperiments.AvaloniaUIDemo.ViewModels;
    using MusicExperiments.Synthesizers;
    using MusicExperiments.Synthesizers.NoteProviders;

    public class KeyboardControl : Control
    {
        private readonly Pen keyPen;

        public KeyboardControl()
        {
            this.keyPen = new(Brushes.Brown, 1);
        }

        public override void Render(DrawingContext context)
        {
            base.Render(context);

            ArgumentNullException.ThrowIfNull(context);

            if (this.DataContext is KeyboardViewModel keyboardViewModel)
            {
                INoteProvider noteProvider = keyboardViewModel.Parent.NoteProvider;
                List<int> notes = [.. noteProvider.GetActiveNotes()];

                double whiteKeyHeight = this.Bounds.Height;
                double blackKeyHeight = whiteKeyHeight * 0.6;

                int totalWhiteKeyCount = Enumerable.Range(keyboardViewModel.FirstNoteIndex, keyboardViewModel.NumKeys).Count(i => NoteUtils.WhiteKeyDegree(i) != -1);
                double whiteKeyWidth = this.Bounds.Width / totalWhiteKeyCount;
                double blackKeyWidth = whiteKeyWidth * 0.5;
                double blackKeyOffset = whiteKeyWidth * 0.7;

                int whiteKeysPassed = 0;
                foreach (int noteIndex in Enumerable.Range(keyboardViewModel.FirstNoteIndex, keyboardViewModel.NumKeys))
                {
                    if (NoteUtils.WhiteKeyDegree(noteIndex) != -1)
                    {
                        Avalonia.Rect rect = new(whiteKeyWidth * whiteKeysPassed, 0, whiteKeyWidth, whiteKeyHeight);

                        IBrush brush = notes.Contains(noteIndex) ? Brushes.Blue : Brushes.White;

                        context.FillRectangle(brush, rect);
                        context.DrawRectangle(this.keyPen, rect);
                        whiteKeysPassed++;
                    }
                }

                whiteKeysPassed = 0;
                foreach (int noteIndex in Enumerable.Range(keyboardViewModel.FirstNoteIndex, keyboardViewModel.NumKeys))
                {
                    if (NoteUtils.WhiteKeyDegree(noteIndex) == -1)
                    {
                        Avalonia.Rect rect = new((whiteKeyWidth * (whiteKeysPassed - 1)) + blackKeyOffset, 0, blackKeyWidth, blackKeyHeight);

                        IBrush brush = notes.Contains(noteIndex) ? Brushes.Blue : Brushes.Black;

                        context.FillRectangle(brush, rect);
                        context.DrawRectangle(this.keyPen, rect);
                    }
                    else
                    {
                        whiteKeysPassed++;
                    }
                }

                this.Dispatcher.Post(this.InvalidateVisual);
            }
        }
    }
}
