namespace MusicExperiments.Synthesizers
{
    public static class NoteUtils
    {
        public static double GetFrequency(int midiNoteNumber)
        {
            int index = midiNoteNumber - 81;

            return Math.Pow(2, index / 12.0) * 440;
        }

        public static int TransposeNoteToMiddleOctave(int midiNoteNumber)
        {
            return GetPitchClass(midiNoteNumber) + (12 * 6);
        }

        public static int GetPitchClass(int midiNoteNumber)
        {
            int pitchClass = midiNoteNumber - (midiNoteNumber / 12 * 12);

            if (pitchClass < 0)
            {
                pitchClass += 12;
            }

            return pitchClass;
        }

        public static int WhiteKeyDegree(int midiNoteNumber)
        {
            return (midiNoteNumber % 12) switch
            {
                0 => 0,
                2 => 1,
                4 => 2,
                5 => 3,
                7 => 4,
                9 => 5,
                11 => 6,
                _ => -1,
            };
        }

        public static int CircleOfFifthsRemap(int pitch, int basePitch)
        {
            int oct = pitch / 12;

            int degree = WhiteKeyDegree(pitch);

            int whiteIndex = (oct * 7) + degree;

            return basePitch + GetPitchClass(whiteIndex * 7);
        }
    }
}
