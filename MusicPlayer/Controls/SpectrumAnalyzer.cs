using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MusicPlayer.Controls
{
    /// <summary>
    /// Custom control that displays audio spectrum as a bar graph with peak indicators
    /// </summary>
    public class SpectrumAnalyzer : Control
    {
        private float[] spectrumData;
        private float[] peakData;
        private float[] peakHoldPositions;
        private readonly int barCount = 64;
        private readonly Timer animationTimer;
        private Color barColor = Color.FromArgb(0, 120, 215);
        private Color peakColor = Color.FromArgb(255, 100, 100);

        public SpectrumAnalyzer()
        {
            spectrumData = new float[barCount];
            peakData = new float[barCount];
            peakHoldPositions = new float[barCount];
            
            SetStyle(ControlStyles.AllPaintingInWmPaint | 
                     ControlStyles.UserPaint | 
                     ControlStyles.OptimizedDoubleBuffer, true);
            
            animationTimer = new Timer();
            animationTimer.Interval = 33; // ~30 FPS
            animationTimer.Tick += AnimationTimer_Tick;
            
            BackColor = Color.Black;
            MinimumSize = new Size(200, 100);
        }

        /// <summary>
        /// Gets or sets the color of the spectrum bars
        /// </summary>
        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color BarColor
        {
            get => barColor;
            set
            {
                barColor = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets the color of the peak indicators
        /// </summary>
        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color PeakColor
        {
            get => peakColor;
            set
            {
                peakColor = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Updates the spectrum data for visualization
        /// </summary>
        public void UpdateSpectrum(float[] newData)
        {
            if (newData == null || newData.Length == 0)
                return;

            int length = Math.Min(newData.Length, spectrumData.Length);
            for (int i = 0; i < length; i++)
            {
                spectrumData[i] = newData[i];
                
                // Update peak hold positions
                if (newData[i] > peakHoldPositions[i])
                {
                    peakHoldPositions[i] = newData[i];
                }
            }
            Invalidate();
        }
        
        /// <summary>
        /// Updates peak spectrum data separately
        /// </summary>
        public void UpdatePeaks(float[] newPeakData)
        {
            if (newPeakData == null || newPeakData.Length == 0)
                return;

            int length = Math.Min(newPeakData.Length, peakData.Length);
            Array.Copy(newPeakData, peakData, length);
        }

        /// <summary>
        /// Starts the spectrum animation
        /// </summary>
        public void Start()
        {
            animationTimer.Start();
        }

        /// <summary>
        /// Stops the spectrum animation
        /// </summary>
        public void Stop()
        {
            animationTimer.Stop();
            Array.Clear(spectrumData, 0, spectrumData.Length);
            Array.Clear(peakData, 0, peakData.Length);
            Array.Clear(peakHoldPositions, 0, peakHoldPositions.Length);
            Invalidate();
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            // Apply decay to spectrum and peak hold indicators
            for (int i = 0; i < spectrumData.Length; i++)
            {
                spectrumData[i] *= 0.88f;
                peakHoldPositions[i] *= 0.97f; // Slower decay for peak indicators
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int width = ClientSize.Width;
            int height = ClientSize.Height;
            
            if (width <= 0 || height <= 0)
                return;

            float barWidth = (float)width / barCount;
            float spacing = Math.Max(1, barWidth * 0.15f);
            float actualBarWidth = barWidth - spacing;

            for (int i = 0; i < barCount; i++)
            {
                float barHeight = spectrumData[i] * height;
                float x = i * barWidth + spacing / 2;
                float y = height - barHeight;

                // Draw bar with gradient
                if (barHeight > 1)
                {
                    // Color interpolation based on bar height (green -> yellow -> red)
                    Color topColor = InterpolateColor(barHeight / height);
                    Color bottomColor = Color.FromArgb(topColor.A / 2, topColor.R / 2, topColor.G / 2, topColor.B / 2);
                    
                    using (LinearGradientBrush brush = new LinearGradientBrush(
                        new RectangleF(x, y - 1, actualBarWidth, barHeight + 1),
                        topColor,
                        bottomColor,
                        LinearGradientMode.Vertical))
                    {
                        g.FillRectangle(brush, x, y, actualBarWidth, barHeight);
                    }
                }

                // Draw peak hold indicator
                float peakY = height - (peakHoldPositions[i] * height);
                if (peakHoldPositions[i] > 0.02f)
                {
                    using (SolidBrush peakBrush = new SolidBrush(peakColor))
                    {
                        g.FillRectangle(peakBrush, x, peakY, actualBarWidth, 2);
                    }
                }
            }
        }
        
        private Color InterpolateColor(float value)
        {
            // Green (low) -> Yellow (mid) -> Red (high)
            value = Math.Max(0, Math.Min(1, value));
            
            if (value < 0.5f)
            {
                // Green to Yellow
                float t = value * 2;
                return Color.FromArgb(255,
                    (int)(t * 255),
                    255,
                    0);
            }
            else
            {
                // Yellow to Red
                float t = (value - 0.5f) * 2;
                return Color.FromArgb(255,
                    255,
                    (int)((1 - t) * 255),
                    0);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                animationTimer?.Stop();
                animationTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
