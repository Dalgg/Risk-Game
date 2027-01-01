using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;

namespace RiskGame.Controls
{
    public sealed class NeonDiceBackgroundControl : Control
    {
        private const int FrameIntervalMilliseconds = 33;
        private const double MaxFrameDeltaSeconds = 0.1;
        private const double DiceCornerRadiusRatio = 0.22;
        private const double PipRadiusRatio = 0.085;
        private const double PipGlowScale = 1.9;
        private const double PipOffsetRatio = 0.24;
        private const double DiceFillAlpha = 9.0;
        private const double DiceGlowThickness = 6.5;
        private const double DiceBorderThickness = 1.8;
        private const byte TopGlowAlpha = 26;
        private const byte BottomGlowAlpha = 22;

        private static readonly Color CyanNeon = Color.Parse("#38BDF8");
        private static readonly Color MagentaNeon = Color.Parse("#E879F9");
        private static readonly Color GoldNeon = Color.Parse("#FBBF24");
        private static readonly Color MintNeon = Color.Parse("#34D399");
        private static readonly Color IndigoNeon = Color.Parse("#818CF8");

        private static readonly LinearGradientBrush BackdropBrush = CreateBackdropBrush();
        private static readonly RadialGradientBrush TopLeftGlowBrush = CreateCornerGlowBrush(
            new RelativePoint(0.14, 0.16, RelativeUnit.Relative),
            Color.FromArgb(TopGlowAlpha, CyanNeon.R, CyanNeon.G, CyanNeon.B));
        private static readonly RadialGradientBrush BottomRightGlowBrush = CreateCornerGlowBrush(
            new RelativePoint(0.86, 0.84, RelativeUnit.Relative),
            Color.FromArgb(BottomGlowAlpha, MagentaNeon.R, MagentaNeon.G, MagentaNeon.B));
        private static readonly Typeface NumberTypeface = new Typeface(
            FontFamily.Default, FontStyle.Normal, FontWeight.ExtraBold);

        private readonly List<AmbientNeonParticle> particles;
        private readonly List<ParticleVisualCache> visualCaches;
        private readonly DispatcherTimer animationTimer;
        private long lastTickTimestamp;

        public NeonDiceBackgroundControl()
        {
            IsHitTestVisible = false;
            ClipToBounds = true;
            particles = CreateParticles();
            visualCaches = CreateVisualCaches(particles);
            animationTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(FrameIntervalMilliseconds)
            };
            animationTimer.Tick += OnAnimationTick;
        }

        internal int ParticleCount => particles.Count;

        internal double GetParticleNormalizedY(int index)
        {
            return particles[index].NormalizedY;
        }

        internal void AdvanceFrame(double deltaSeconds)
        {
            double clampedDelta = Math.Clamp(deltaSeconds, 0.0, MaxFrameDeltaSeconds);
            for (int index = 0; index < particles.Count; index++)
            {
                particles[index].Advance(clampedDelta);
            }
        }

        public override void Render(DrawingContext context)
        {
            base.Render(context);
            if (Bounds.Width <= 0.0 || Bounds.Height <= 0.0)
            {
                return;
            }

            Rect viewport = new Rect(0.0, 0.0, Bounds.Width, Bounds.Height);
            context.FillRectangle(BackdropBrush, viewport);
            context.FillRectangle(TopLeftGlowBrush, viewport);
            context.FillRectangle(BottomRightGlowBrush, viewport);

            for (int index = 0; index < particles.Count; index++)
            {
                RenderParticle(context, particles[index], visualCaches[index]);
            }
        }

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs eventArgs)
        {
            base.OnAttachedToVisualTree(eventArgs);
            lastTickTimestamp = Stopwatch.GetTimestamp();
            animationTimer.Start();
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs eventArgs)
        {
            animationTimer.Stop();
            base.OnDetachedFromVisualTree(eventArgs);
        }

        private void OnAnimationTick(object? sender, EventArgs eventArgs)
        {
            long currentTimestamp = Stopwatch.GetTimestamp();
            double deltaSeconds = (double)(currentTimestamp - lastTickTimestamp) / Stopwatch.Frequency;
            lastTickTimestamp = currentTimestamp;
            AdvanceFrame(deltaSeconds);
            InvalidateVisual();
        }

        private void RenderParticle(
            DrawingContext context, AmbientNeonParticle particle, ParticleVisualCache cache)
        {
            double horizontalOffset = Math.Sin(particle.DriftPhase) * particle.DriftAmplitude;
            double centerX = (particle.NormalizedX * Bounds.Width) + horizontalOffset;
            double centerY = particle.NormalizedY * Bounds.Height;

            Matrix transform = Matrix.CreateRotation(particle.AngleRadians)
                * Matrix.CreateTranslation(centerX, centerY);

            using (context.PushTransform(transform))
            {
                if (particle.IsDice)
                {
                    DrawDice(context, particle, cache);
                }
                else
                {
                    DrawNumber(context, cache);
                }
            }
        }

        private static void DrawDice(
            DrawingContext context, AmbientNeonParticle particle, ParticleVisualCache cache)
        {
            double halfSize = particle.Size * 0.5;
            double cornerRadius = particle.Size * DiceCornerRadiusRatio;
            Rect bounds = new Rect(-halfSize, -halfSize, particle.Size, particle.Size);
            context.DrawRectangle(cache.FillBrush, cache.GlowPen, bounds, cornerRadius, cornerRadius);
            context.DrawRectangle(null, cache.BorderPen, bounds, cornerRadius, cornerRadius);

            double pipRadius = particle.Size * PipRadiusRatio;
            double glowRadius = pipRadius * PipGlowScale;
            double offset = particle.Size * PipOffsetRatio;
            IReadOnlyList<Point> pips = GetPipCoordinates(particle.Value, offset);

            for (int index = 0; index < pips.Count; index++)
            {
                Point pipCenter = pips[index];
                context.DrawEllipse(cache.GlowBrush, null, pipCenter, glowRadius, glowRadius);
                context.DrawEllipse(cache.CoreBrush, null, pipCenter, pipRadius, pipRadius);
            }
        }

        private static void DrawNumber(DrawingContext context, ParticleVisualCache cache)
        {
            FormattedText glowText = cache.GlowFormattedText;
            Point glowOrigin = new Point(-glowText.Width * 0.5, -glowText.Height * 0.5);
            context.DrawText(glowText, glowOrigin);

            FormattedText coreText = cache.CoreFormattedText;
            Point coreOrigin = new Point(-coreText.Width * 0.5, -coreText.Height * 0.5);
            context.DrawText(coreText, coreOrigin);
        }

        private static IReadOnlyList<Point> GetPipCoordinates(int value, double offset)
        {
            switch (value)
            {
                case 1:
                    return new Point[] { new Point(0.0, 0.0) };
                case 2:
                    return new Point[] { new Point(-offset, -offset), new Point(offset, offset) };
                case 3:
                    return new Point[]
                    {
                        new Point(-offset, -offset),
                        new Point(0.0, 0.0),
                        new Point(offset, offset)
                    };
                case 4:
                    return new Point[]
                    {
                        new Point(-offset, -offset),
                        new Point(offset, -offset),
                        new Point(-offset, offset),
                        new Point(offset, offset)
                    };
                case 5:
                    return new Point[]
                    {
                        new Point(-offset, -offset),
                        new Point(offset, -offset),
                        new Point(0.0, 0.0),
                        new Point(-offset, offset),
                        new Point(offset, offset)
                    };
                default:
                    return new Point[]
                    {
                        new Point(-offset, -offset),
                        new Point(offset, -offset),
                        new Point(-offset, 0.0),
                        new Point(offset, 0.0),
                        new Point(-offset, offset),
                        new Point(offset, offset)
                    };
            }
        }

        private static LinearGradientBrush CreateBackdropBrush()
        {
            return new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0.0, 0.0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1.0, 1.0, RelativeUnit.Relative),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.Parse("#121524"), 0.0),
                    new GradientStop(Color.Parse("#181C2E"), 0.52),
                    new GradientStop(Color.Parse("#111421"), 1.0)
                }
            };
        }

        private static RadialGradientBrush CreateCornerGlowBrush(RelativePoint center, Color color)
        {
            return new RadialGradientBrush
            {
                Center = center,
                GradientOrigin = center,
                RadiusX = new RelativeScalar(0.55, RelativeUnit.Relative),
                RadiusY = new RelativeScalar(0.55, RelativeUnit.Relative),
                GradientStops = new GradientStops
                {
                    new GradientStop(color, 0.0),
                    new GradientStop(Colors.Transparent, 1.0)
                }
            };
        }

        private static List<AmbientNeonParticle> CreateParticles()
        {
            AmbientNeonSpec[] specs = new AmbientNeonSpec[]
            {
                new AmbientNeonSpec
                {
                    IsDice = true, Value = 6, NormalizedX = 0.07, NormalizedY = 0.14, Size = 54,
                    VelocityY = -0.015, DriftPhase = 0.2, DriftAmplitude = 14, DriftSpeed = 0.45,
                    AngleRadians = 0.25, AngularVelocity = 0.12,
                    NeonColor = CyanNeon, CoreAlpha = 44, GlowAlpha = 18
                },
                new AmbientNeonSpec
                {
                    IsDice = false, Value = 7, NormalizedX = 0.18, NormalizedY = 0.36, Size = 42,
                    VelocityY = -0.019, DriftPhase = 1.4, DriftAmplitude = 10, DriftSpeed = 0.55,
                    AngleRadians = -0.18, AngularVelocity = -0.08,
                    NeonColor = GoldNeon, CoreAlpha = 42, GlowAlpha = 18
                },
                new AmbientNeonSpec
                {
                    IsDice = true, Value = 3, NormalizedX = 0.11, NormalizedY = 0.68, Size = 44,
                    VelocityY = -0.022, DriftPhase = 2.6, DriftAmplitude = 16, DriftSpeed = 0.42,
                    AngleRadians = -0.40, AngularVelocity = 0.16,
                    NeonColor = MagentaNeon, CoreAlpha = 38, GlowAlpha = 16
                },
                new AmbientNeonSpec
                {
                    IsDice = false, Value = 12, NormalizedX = 0.05, NormalizedY = 0.90, Size = 30,
                    VelocityY = -0.014, DriftPhase = 3.8, DriftAmplitude = 12, DriftSpeed = 0.50,
                    AngleRadians = 0.12, AngularVelocity = -0.09,
                    NeonColor = MintNeon, CoreAlpha = 34, GlowAlpha = 14
                },
                new AmbientNeonSpec
                {
                    IsDice = true, Value = 5, NormalizedX = 0.28, NormalizedY = 0.82, Size = 48,
                    VelocityY = -0.017, DriftPhase = 0.9, DriftAmplitude = 13, DriftSpeed = 0.38,
                    AngleRadians = 0.55, AngularVelocity = -0.14,
                    NeonColor = IndigoNeon, CoreAlpha = 36, GlowAlpha = 16
                },
                new AmbientNeonSpec
                {
                    IsDice = false, Value = 2, NormalizedX = 0.32, NormalizedY = 0.12, Size = 32,
                    VelocityY = -0.024, DriftPhase = 4.1, DriftAmplitude = 9, DriftSpeed = 0.62,
                    AngleRadians = -0.10, AngularVelocity = 0.07,
                    NeonColor = CyanNeon, CoreAlpha = 32, GlowAlpha = 13
                },
                new AmbientNeonSpec
                {
                    IsDice = true, Value = 1, NormalizedX = 0.44, NormalizedY = 0.26, Size = 38,
                    VelocityY = -0.013, DriftPhase = 1.9, DriftAmplitude = 11, DriftSpeed = 0.44,
                    AngleRadians = 0.30, AngularVelocity = 0.18,
                    NeonColor = GoldNeon, CoreAlpha = 34, GlowAlpha = 14
                },
                new AmbientNeonSpec
                {
                    IsDice = false, Value = 9, NormalizedX = 0.49, NormalizedY = 0.60, Size = 36,
                    VelocityY = -0.020, DriftPhase = 5.0, DriftAmplitude = 14, DriftSpeed = 0.47,
                    AngleRadians = 0.15, AngularVelocity = -0.10,
                    NeonColor = MagentaNeon, CoreAlpha = 30, GlowAlpha = 12
                },
                new AmbientNeonSpec
                {
                    IsDice = false, Value = 4, NormalizedX = 0.56, NormalizedY = 0.94, Size = 28,
                    VelocityY = -0.016, DriftPhase = 2.1, DriftAmplitude = 10, DriftSpeed = 0.58,
                    AngleRadians = -0.22, AngularVelocity = 0.08,
                    NeonColor = IndigoNeon, CoreAlpha = 32, GlowAlpha = 13
                },
                new AmbientNeonSpec
                {
                    IsDice = true, Value = 4, NormalizedX = 0.63, NormalizedY = 0.18, Size = 58,
                    VelocityY = -0.018, DriftPhase = 3.2, DriftAmplitude = 16, DriftSpeed = 0.40,
                    AngleRadians = -0.28, AngularVelocity = 0.11,
                    NeonColor = MintNeon, CoreAlpha = 40, GlowAlpha = 17
                },
                new AmbientNeonSpec
                {
                    IsDice = false, Value = 11, NormalizedX = 0.70, NormalizedY = 0.46, Size = 34,
                    VelocityY = -0.023, DriftPhase = 0.6, DriftAmplitude = 12, DriftSpeed = 0.52,
                    AngleRadians = 0.08, AngularVelocity = -0.07,
                    NeonColor = CyanNeon, CoreAlpha = 34, GlowAlpha = 14
                },
                new AmbientNeonSpec
                {
                    IsDice = true, Value = 2, NormalizedX = 0.76, NormalizedY = 0.76, Size = 42,
                    VelocityY = -0.015, DriftPhase = 4.4, DriftAmplitude = 13, DriftSpeed = 0.46,
                    AngleRadians = 0.42, AngularVelocity = -0.15,
                    NeonColor = GoldNeon, CoreAlpha = 38, GlowAlpha = 16
                },
                new AmbientNeonSpec
                {
                    IsDice = false, Value = 6, NormalizedX = 0.82, NormalizedY = 0.10, Size = 38,
                    VelocityY = -0.021, DriftPhase = 1.1, DriftAmplitude = 11, DriftSpeed = 0.49,
                    AngleRadians = -0.15, AngularVelocity = 0.09,
                    NeonColor = MagentaNeon, CoreAlpha = 36, GlowAlpha = 15
                },
                new AmbientNeonSpec
                {
                    IsDice = true, Value = 5, NormalizedX = 0.89, NormalizedY = 0.34, Size = 52,
                    VelocityY = -0.016, DriftPhase = 2.9, DriftAmplitude = 15, DriftSpeed = 0.39,
                    AngleRadians = 0.18, AngularVelocity = 0.13,
                    NeonColor = CyanNeon, CoreAlpha = 44, GlowAlpha = 18
                },
                new AmbientNeonSpec
                {
                    IsDice = false, Value = 8, NormalizedX = 0.93, NormalizedY = 0.64, Size = 44,
                    VelocityY = -0.019, DriftPhase = 5.4, DriftAmplitude = 10, DriftSpeed = 0.54,
                    AngleRadians = -0.20, AngularVelocity = -0.10,
                    NeonColor = IndigoNeon, CoreAlpha = 40, GlowAlpha = 17
                },
                new AmbientNeonSpec
                {
                    IsDice = true, Value = 6, NormalizedX = 0.86, NormalizedY = 0.92, Size = 46,
                    VelocityY = -0.025, DriftPhase = 3.5, DriftAmplitude = 14, DriftSpeed = 0.43,
                    AngleRadians = -0.35, AngularVelocity = 0.17,
                    NeonColor = MintNeon, CoreAlpha = 36, GlowAlpha = 15
                },
                new AmbientNeonSpec
                {
                    IsDice = false, Value = 10, NormalizedX = 0.24, NormalizedY = 0.54, Size = 30,
                    VelocityY = -0.014, DriftPhase = 4.7, DriftAmplitude = 12, DriftSpeed = 0.51,
                    AngleRadians = 0.10, AngularVelocity = 0.06,
                    NeonColor = MintNeon, CoreAlpha = 32, GlowAlpha = 13
                },
                new AmbientNeonSpec
                {
                    IsDice = true, Value = 3, NormalizedX = 0.66, NormalizedY = 0.88, Size = 40,
                    VelocityY = -0.020, DriftPhase = 1.6, DriftAmplitude = 13, DriftSpeed = 0.48,
                    AngleRadians = 0.48, AngularVelocity = -0.13,
                    NeonColor = MagentaNeon, CoreAlpha = 36, GlowAlpha = 15
                }
            };

            List<AmbientNeonParticle> created = new List<AmbientNeonParticle>(specs.Length);
            for (int index = 0; index < specs.Length; index++)
            {
                created.Add(new AmbientNeonParticle(specs[index]));
            }

            return created;
        }

        private static List<ParticleVisualCache> CreateVisualCaches(List<AmbientNeonParticle> sourceParticles)
        {
            List<ParticleVisualCache> caches = new List<ParticleVisualCache>(sourceParticles.Count);
            for (int index = 0; index < sourceParticles.Count; index++)
            {
                caches.Add(new ParticleVisualCache(sourceParticles[index]));
            }

            return caches;
        }

        private sealed class ParticleVisualCache
        {
            public ParticleVisualCache(AmbientNeonParticle particle)
            {
                Color baseColor = particle.NeonColor;
                Color coreColor = Color.FromArgb(particle.CoreAlpha, baseColor.R, baseColor.G, baseColor.B);
                Color glowColor = Color.FromArgb(particle.GlowAlpha, baseColor.R, baseColor.G, baseColor.B);
                Color fillColor = Color.FromArgb((byte)DiceFillAlpha, baseColor.R, baseColor.G, baseColor.B);

                CoreBrush = new SolidColorBrush(coreColor);
                GlowBrush = new SolidColorBrush(glowColor);
                FillBrush = new SolidColorBrush(fillColor);
                BorderPen = new Pen(CoreBrush, DiceBorderThickness);
                GlowPen = new Pen(GlowBrush, DiceGlowThickness);

                string label = particle.Value.ToString(CultureInfo.InvariantCulture);
                CoreFormattedText = new FormattedText(
                    label, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                    NumberTypeface, particle.Size, CoreBrush);
                GlowFormattedText = new FormattedText(
                    label, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                    NumberTypeface, particle.Size * 1.12, GlowBrush);
            }

            public SolidColorBrush CoreBrush { get; }

            public SolidColorBrush GlowBrush { get; }

            public SolidColorBrush FillBrush { get; }

            public Pen BorderPen { get; }

            public Pen GlowPen { get; }

            public FormattedText CoreFormattedText { get; }

            public FormattedText GlowFormattedText { get; }
        }
    }
}
