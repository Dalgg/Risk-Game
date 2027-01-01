extern alias Client;

using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using RiskGame.Server.Tests.Builders;
using Xunit;
using NeonDiceBackgroundControl = Client::RiskGame.Controls.NeonDiceBackgroundControl;

namespace RiskGame.Server.Tests
{
    public sealed class NeonDiceBackgroundTests
    {
        private const int ExpectedParticleCount = 18;
        private const double TestFrameDeltaSeconds = 0.05;
        private const double LargeFrameStepSeconds = 0.1;
        private const int WrapIterationCount = 1500;
        private const double ViewportWidth = 1280.0;
        private const double ViewportHeight = 720.0;

        [Fact]
        public void Constructor_DisablesHitTestingAndClipsBounds()
        {
            ProfileTestApplication.Run(() =>
            {
                NeonDiceBackgroundControl background = new NeonDiceBackgroundControl();

                Assert.False(background.IsHitTestVisible);
                Assert.True(background.ClipToBounds);
                Assert.Equal(ExpectedParticleCount, background.ParticleCount);
            });
        }

        [Fact]
        public void AdvanceFrame_MovesParticlesUpwardAndWrapsCleanly()
        {
            ProfileTestApplication.Run(() =>
            {
                NeonDiceBackgroundControl background = new NeonDiceBackgroundControl();
                double initialY = background.GetParticleNormalizedY(0);

                background.AdvanceFrame(TestFrameDeltaSeconds);
                double movedY = background.GetParticleNormalizedY(0);

                Assert.True(movedY < initialY);

                for (int step = 0; step < WrapIterationCount; step++)
                {
                    background.AdvanceFrame(LargeFrameStepSeconds);
                }

                double wrappedY = background.GetParticleNormalizedY(0);
                Assert.False(double.IsNaN(wrappedY));
                Assert.False(double.IsInfinity(wrappedY));
                Assert.InRange(wrappedY, -0.10, 1.10);
            });
        }

        [Fact]
        public void WindowTemplate_IncludesAnimatedNeonBackground()
        {
            ProfileTestApplication.Run(() =>
            {
                using ProfileWindowBuilder setup = new ProfileWindowBuilder();
                setup.Window.Width = ViewportWidth;
                setup.Window.Height = ViewportHeight;
                setup.Window.Show();
                setup.Window.Measure(new Size(ViewportWidth, ViewportHeight));
                setup.Window.Arrange(new Rect(0.0, 0.0, ViewportWidth, ViewportHeight));

                NeonDiceBackgroundControl? background = setup.Window
                    .GetVisualDescendants()
                    .OfType<NeonDiceBackgroundControl>()
                    .FirstOrDefault();

                Assert.NotNull(background);
                Assert.False(background.IsHitTestVisible);
            });
        }
    }
}
