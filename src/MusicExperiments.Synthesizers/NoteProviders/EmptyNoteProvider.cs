namespace MusicExperiments.Synthesizers.NoteProviders
{
    /// <summary>
    /// A note provider that is always empty.
    /// </summary>
    public class EmptyNoteProvider : INoteProvider
    {
        public IEnumerable<int> GetActiveNotes() => [];
    }
}
