namespace MusicExperiments.AvaloniaUIDemo.Views
{
    using Avalonia;
    using Avalonia.Controls;
    using Avalonia.Media;
    using Avalonia.Rendering.SceneGraph;
    using Avalonia.Skia;
    using MusicExperiments.AvaloniaUIDemo.ViewModels;
    using MusicExperiments.Synthesizers;
    using MusicExperiments.Synthesizers.NoteProviders;
    using SkiaSharp;

    public class CircleOfFifthsControl : Control
    {
        private readonly Pen pen0;

        public CircleOfFifthsControl()
        {
            this.pen0 = new(Brushes.Brown, 1);
        }

        public override void Render(DrawingContext context)
        {
            base.Render(context);

            ArgumentNullException.ThrowIfNull(context);

            if (this.DataContext is CircleOfFifthsViewModel circleOfFifthsViewModel)
            {
                INoteProvider noteProvider = circleOfFifthsViewModel.Parent.NoteProvider;
                List<int> notes = [.. noteProvider.GetActiveNotes()];

                bool[] activeClasses = new bool[12];

                foreach (int note in notes)
                {
                    activeClasses[NoteUtils.GetPitchClass((note * 7) + circleOfFifthsViewModel.CircleTransposition)] = true;
                }

                using var drawOp = new CustomDraw(this.Bounds, ctx =>
                {
                    var f = ctx.TryGetFeature<ISkiaSharpApiLeaseFeature>();
                    if (f is null)
                    {
                        return;
                    }

                    using var lease = f.Lease();
                    var canvas = lease.SkCanvas;

                    double bigRadius = Math.Min(this.Bounds.Width, this.Bounds.Height);

                    double r0 = bigRadius * 0.4;
                    double r1 = bigRadius * 0.095;

                    double w1 = 2;

                    for (int i = 0; i < 12; i++)
                    {
                        double x = (Math.Sin(2.0 * Math.PI * i / 12.0) * r0) + (this.Bounds.Width / 2);
                        double y = (-Math.Cos(2.0 * Math.PI * i / 12.0) * r0) + (this.Bounds.Height / 2);

                        SKColorF fill = activeClasses[i] ? this.ClassColor(i) : new(1, 1, 1);
                        SKColorF stroke = this.ClassColor(i);

                        canvas.DrawCircle((float)x, (float)y, (float)r1, new SKPaint() { IsAntialias = true, Style = SKPaintStyle.Fill, ColorF = fill });
                        canvas.DrawCircle((float)x, (float)y, (float)r1, new SKPaint() { IsAntialias = true, Style = SKPaintStyle.Stroke, ColorF = stroke, StrokeWidth = (float)w1 });
                    }
                });

                context.Custom(drawOp);

                this.Dispatcher.Post(this.InvalidateVisual);
            }
        }

#pragma warning disable CA1822 // Mark members as static
        private SKColorF ClassColor(int index)
#pragma warning restore CA1822 // Mark members as static
        {
            return index switch
            {
                0 => new(0.0f, 0.0f, 1.0f),
                1 => new(0.0f, 0.5f, 1.0f),
                2 => new(0.0f, 1.0f, 1.0f),
                3 => new(0.0f, 1.0f, 0.5f),
                4 => new(0.0f, 1.0f, 0.0f),
                5 => new(0.5f, 1.0f, 0.0f),
                6 => new(1.0f, 1.0f, 0.0f),
                7 => new(1.0f, 0.5f, 0.0f),
                8 => new(1.0f, 0.0f, 0.0f),
                9 => new(1.0f, 0.0f, 0.5f),
                10 => new(1.0f, 0.0f, 1.0f),
                11 => new(0.5f, 0.0f, 1.0f),
                _ => new(0.0f, 0.0f, 0.0f),
            };
        }

        private sealed class CustomDraw : ICustomDrawOperation
        {
            public CustomDraw(Rect bounds, Action<ImmediateDrawingContext> action)
            {
                this.Bounds = bounds;
                this.Action = action;
            }

            public Rect Bounds { get; }

            public Action<ImmediateDrawingContext> Action { get; }

            public void Dispose()
            {
            }

            public bool Equals(ICustomDrawOperation? other)
            {
                return false;
            }

            public bool HitTest(Point p)
            {
                return this.Bounds.Contains(p);
            }

            public void Render(ImmediateDrawingContext context)
            {
                this.Action(context);
            }
        }
    }
}
