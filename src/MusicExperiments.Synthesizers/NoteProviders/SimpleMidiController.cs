namespace MusicExperiments.Synthesizers.NoteProviders
{
    using NAudio.Midi;

    public sealed class SimpleMidiController : INoteProvider, IDisposable
    {
        private readonly Lock cookie = new();
        private readonly MidiIn midiIn;
        private readonly HashSet<int> pitches = [];

        public SimpleMidiController(int deviceNo)
        {
            this.midiIn = new(deviceNo);
            this.midiIn.MessageReceived += this.MidiIn_MessageReceived;
        }

        public void Start()
        {
            this.midiIn.Start();
        }

        public void Stop()
        {
            this.midiIn.Stop();
        }

        public void Dispose()
        {
            this.midiIn.Dispose();
        }

        public IEnumerable<int> GetActiveNotes()
        {
            lock (this.cookie)
            {
                return [.. this.pitches];
            }
        }

        private void MidiIn_MessageReceived(object? sender, MidiInMessageEventArgs e)
        {
            if (e.MidiEvent is NoteEvent noteEvent)
            {
                lock (this.cookie)
                {
                    if (MidiEvent.IsNoteOn(noteEvent))
                    {
                        this.pitches.Add(noteEvent.NoteNumber);
                    }
                    else
                    {
                        this.pitches.Remove(noteEvent.NoteNumber);
                    }
                }
            }
        }
    }
}
