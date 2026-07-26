namespace MusicExperiments.Synthesizers
{
    public interface IOscillator
    {
        /// <summary>
        /// Gets the current wave value.
        /// </summary>
        double Value { get; }

        /// <summary>
        /// Advances the synthesizer.
        /// </summary>
        /// <param name="delta">The elapsed time since the last sample.</param>
        void Advance(double delta);
    }
}
