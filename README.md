# Music Experiments

This project contains some basic musical exploration tools.

The tools require a MIDI controller to function.

# Shepard Tone synthesizer

Imitates the shepard tone audio illusion as a keyboard instrument, using sine waves in many octaves.
An ascending scale sounds as if it is both rising in tone and looping around, but in a smooth way.

When playing chords, since many octaves play at once for each note, voice leading is normalized.

# Harmony visualizer

Visualizes the notes in the circle of fifths.
A rainbow of colors is assigned to the 12 fifths.
This makes harmonic distances correspond to color contrast.

The visualizer has a mode where the white keys are remapped to the circle of fifths progression.
This makes chord being fixed in shape, and transposition is exactly translating horizontally on the keyboard.


![Harmonic Visualizer Preview](preview.png)

To play sounds in the visualizer you need to create a synth and connect a MIDI controller.
