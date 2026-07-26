namespace MusicExperiments.ConsoleDemo
{
    using MusicExperiments.Synthesizers.NoteProviders;
    using MusicExperiments.Synthesizers.Shepard;

    public static class Program
    {
        [STAThread]
        public static void Main()
        {
            using ShepardSynth shepardSynth = new(sampleRate: 44100, channels: 2, latency: 50)
            {
                NumOscillatorsAbove = 4,
                NumOscillatorsBelow = 2,
                Spread = 10,
            };

            SimpleMidiController simpleMidiController = new(deviceNo: 0);

            simpleMidiController.Start();

            shepardSynth.NoteProvider = simpleMidiController;

            Task.Run(shepardSynth.Play);

            while (true)
            {
                Thread.Sleep(10000);
            }
        }
    }
}
