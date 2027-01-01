using System;
using Avalonia.Media;

namespace RiskGame.Controls
{
    internal sealed class AmbientNeonSpec
    {
        public bool IsDice { get; init; }

        public int Value { get; init; }

        public double NormalizedX { get; init; }

        public double NormalizedY { get; init; }

        public double Size { get; init; }

        public double VelocityY { get; init; }

        public double DriftPhase { get; init; }

        public double DriftAmplitude { get; init; }

        public double DriftSpeed { get; init; }

        public double AngleRadians { get; init; }

        public double AngularVelocity { get; init; }

        public Color NeonColor { get; init; }

        public byte CoreAlpha { get; init; }

        public byte GlowAlpha { get; init; }
    }

    internal sealed class AmbientNeonParticle
    {
        private const double WrapTopMargin = -0.10;
        private const double WrapBottomPosition = 1.10;
        private const double TwoPi = Math.PI * 2.0;

        public AmbientNeonParticle(AmbientNeonSpec specification)
        {
            IsDice = specification.IsDice;
            Value = specification.Value;
            NormalizedX = specification.NormalizedX;
            NormalizedY = specification.NormalizedY;
            Size = specification.Size;
            VelocityY = specification.VelocityY;
            DriftPhase = specification.DriftPhase;
            DriftAmplitude = specification.DriftAmplitude;
            DriftSpeed = specification.DriftSpeed;
            AngleRadians = specification.AngleRadians;
            AngularVelocity = specification.AngularVelocity;
            NeonColor = specification.NeonColor;
            CoreAlpha = specification.CoreAlpha;
            GlowAlpha = specification.GlowAlpha;
        }

        public bool IsDice { get; }

        public int Value { get; }

        public double NormalizedX { get; }

        public double NormalizedY { get; private set; }

        public double Size { get; }

        public double VelocityY { get; }

        public double DriftPhase { get; private set; }

        public double DriftAmplitude { get; }

        public double DriftSpeed { get; }

        public double AngleRadians { get; private set; }

        public double AngularVelocity { get; }

        public Color NeonColor { get; }

        public byte CoreAlpha { get; }

        public byte GlowAlpha { get; }

        public void Advance(double deltaSeconds)
        {
            if (deltaSeconds <= 0.0 || double.IsNaN(deltaSeconds) || double.IsInfinity(deltaSeconds))
            {
                return;
            }

            NormalizedY += VelocityY * deltaSeconds;
            if (NormalizedY < WrapTopMargin)
            {
                NormalizedY = WrapBottomPosition;
            }

            DriftPhase = WrapAngle(DriftPhase + (DriftSpeed * deltaSeconds));
            AngleRadians = WrapAngle(AngleRadians + (AngularVelocity * deltaSeconds));
        }

        private static double WrapAngle(double angleRadians)
        {
            double wrapped = angleRadians % TwoPi;
            if (wrapped < 0.0)
            {
                wrapped += TwoPi;
            }

            return wrapped;
        }
    }
}
