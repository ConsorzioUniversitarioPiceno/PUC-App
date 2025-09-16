using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Controls
{
    public class CircularGauge : ContentView, IDrawable
    {
        readonly GraphicsView _gv;
        readonly Label _label;

        double _animatedProgress = 0; // 0..1 usato per disegnare

        public CircularGauge()
        {
            _gv = new GraphicsView { Drawable = this };
            _label = new Label
            {
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center,
                FontAttributes = FontAttributes.Bold,
                FontSize = 24,
                TextColor = Colors.Black
            };

            var grid = new Grid();
            grid.Children.Add(_gv);
            grid.Children.Add(_label);
            Content = grid;
        }

        // ---- Numero da mostrare al centro ----
        public static readonly BindableProperty ValueProperty =
            BindableProperty.Create(nameof(Value), typeof(int), typeof(CircularGauge), 0,
                propertyChanged: (b, _, __) =>
                {
                    var g = (CircularGauge)b;
                    g._label.Text = g.Value.ToString("N0");
                });

        public int Value
        {
            get => (int)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        // ---- Aspetto grafico ----
        public static readonly BindableProperty StrokeThicknessProperty =
            BindableProperty.Create(nameof(StrokeThickness), typeof(float), typeof(CircularGauge), 14f,
                propertyChanged: (b, _, __) => ((CircularGauge)b)._gv.Invalidate());

        public float StrokeThickness
        {
            get => (float)GetValue(StrokeThicknessProperty);
            set => SetValue(StrokeThicknessProperty, value);
        }

        public static readonly BindableProperty TrackColorProperty =
            BindableProperty.Create(nameof(TrackColor), typeof(Color), typeof(CircularGauge), Color.FromArgb("#E5E5E5"),
                propertyChanged: (b, _, __) => ((CircularGauge)b)._gv.Invalidate());

        public Color TrackColor
        {
            get => (Color)GetValue(TrackColorProperty);
            set => SetValue(TrackColorProperty, value);
        }

        public static readonly BindableProperty ProgressColorProperty =
            BindableProperty.Create(nameof(ProgressColor), typeof(Color), typeof(CircularGauge), Color.FromArgb("#1A2A48"),
                propertyChanged: (b, _, __) => ((CircularGauge)b)._gv.Invalidate());

        public Color ProgressColor
        {
            get => (Color)GetValue(ProgressColorProperty);
            set => SetValue(ProgressColorProperty, value);
        }

        // ---- Durata animazione ----
        public static readonly BindableProperty DurationMsProperty =
            BindableProperty.Create(nameof(DurationMs), typeof(uint), typeof(CircularGauge), (uint)1500);

        public uint DurationMs
        {
            get => (uint)GetValue(DurationMsProperty);
            set => SetValue(DurationMsProperty, value);
        }

        // ---- API pubblica: chiami tu quando vuoi ----
        public void StartAnimation(Easing? easing = null)
        {
            easing ??= Easing.CubicOut;
            this.AbortAnimation("circular_gauge");

            var anim = new Animation(v =>
            {
                _animatedProgress = v;
                _gv.Invalidate();
            }, 0, 1); // da 0% a 100%

            anim.Commit(this, "circular_gauge", 16, DurationMs, easing);
        }

        // ---- Disegno ----
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            float size = (float)Math.Min(dirtyRect.Width, dirtyRect.Height);
            float cx = dirtyRect.Center.X;
            float cy = dirtyRect.Center.Y;
            float r = size / 2f - StrokeThickness / 2f;

            canvas.Antialias = true;
            canvas.StrokeLineCap = LineCap.Round;
            canvas.StrokeSize = StrokeThickness;

            // track
            canvas.StrokeColor = TrackColor;
            canvas.DrawCircle(new PointF(cx, cy), r);

            // progress
            canvas.StrokeColor = ProgressColor;
            float sweep = (float)(360 * _animatedProgress);
            canvas.DrawArc(cx - r, cy - r, r * 2, r * 2, -90, sweep, false, false);
        }
    }
}