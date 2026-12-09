using System;
using System.Drawing;
using System.Windows.Forms;

namespace RaceLog
{
    internal sealed class TransferProgressBar : ProgressBar
    {
        private readonly Timer animation;
        private int animationPosition;

        public TransferProgressBar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Style = ProgressBarStyle.Continuous;
            animation = new Timer { Interval = 30 };
            animation.Tick += (sender, args) =>
            {
                animationPosition = (animationPosition + 7) % Math.Max(1, Width + SegmentWidth);
                Invalidate();
            };
        }

        internal void ShowPercent(int percent)
        {
            animation.Stop();
            Value = percent;
            Invalidate();
        }

        internal void ShowIndeterminate()
        {
            animationPosition = 0;
            animation.Start();
            Invalidate();
        }

        private int SegmentWidth => Math.Max(12, ClientSize.Width / 6);

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(BackColor);
            using (var fill = new SolidBrush(ForeColor))
            {
                if (animation.Enabled)
                    e.Graphics.FillRectangle(fill, animationPosition - SegmentWidth, 0, SegmentWidth, Height);
                else
                    e.Graphics.FillRectangle(fill, 0, 0, (int)((long)Width * Value / Maximum), Height);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                animation.Dispose();
            base.Dispose(disposing);
        }
    }
}
