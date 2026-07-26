namespace MusicExperiments.Synthesizers.NoteProviders
{
    /// <summary>
    /// An abstract provider of notes.
    /// </summary>
    /// <remarks>
    /// This interface does not consider note velocity.
    /// </remarks>
    public interface INoteProvider
    {
        /// <summary>
        /// Gets a thread safe enumerator that provides the active notes, i.e, the notes that are currently being played.
        /// </summary>
        /// <returns>An enumerator that provides the active notes.</returns>
        IEnumerable<int> GetActiveNotes();
    }
}
