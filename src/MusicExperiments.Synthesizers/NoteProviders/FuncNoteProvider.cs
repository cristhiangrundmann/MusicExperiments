namespace MusicExperiments.Synthesizers.NoteProviders
{
    /// <summary>
    /// A note provider based on a factory.
    /// </summary>
    public class FuncNoteProvider : INoteProvider
    {
        public FuncNoteProvider(Func<IEnumerable<int>> func)
        {
            this.Func = func;
        }

        public Func<IEnumerable<int>> Func { get; }

        public IEnumerable<int> GetActiveNotes()
        {
            return this.Func();
        }
    }
}
