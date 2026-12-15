using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace TsmReference.UI
{
    /// <summary>
    /// 엠코 RTPM & RPPM 통합 버전에서 사용.
    /// </summary>
    public class PartialHighlightLabel : Label
    {
        public string HighlightText { get; set; }
        public Color HighlightForeColor { get; set; } = Color.Red;
        public Color HighlightBackColor { get; set; } = Color.Black;

        protected override void OnPaint(PaintEventArgs e)
        {
            var splitedLines = Text.Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            var textSize = TextRenderer.MeasureText(Text, Font);
            var oneLineHeight = textSize.Height / (decimal)splitedLines.Length;
            var drawTop = Height / (decimal)splitedLines.Length - oneLineHeight;

            var drawPoint = new Point(3, (int)drawTop);

            for (int i = 0; i < splitedLines?.Length; i++)
            {
                if (!string.IsNullOrEmpty(splitedLines[i]) && !string.IsNullOrEmpty(HighlightText))
                {
                    var idx1 = splitedLines[i].IndexOf(HighlightText);
                    if (idx1 != -1)
                    {
                        var splited1 = new string(splitedLines[i].Take(idx1).ToArray());
                        var splited2 = new string(splitedLines[i].Skip(idx1 + HighlightText.Length).ToArray());//Text.Substring(idx1 + HighlightText.Length, Text.Length - (idx1HighlightText.Length);

                        Font normalFont = this.Font;

                        Font boldFont = new Font(normalFont, FontStyle.Bold);

                        Size boldSize = TextRenderer.MeasureText(HighlightText, boldFont);
                        Size normalSize1 = TextRenderer.MeasureText(splited1, normalFont);
                        Size normalSize2 = TextRenderer.MeasureText(splited2, normalFont);

                        Rectangle normalRect1 = new Rectangle(drawPoint, normalSize1);
                        Rectangle boldRect = new Rectangle(normalRect1.Right, normalRect1.Top, boldSize.Width, boldSize.Height);
                        Rectangle normalRect2 = new Rectangle(boldRect.Right, boldRect.Top, normalSize2.Width, normalSize2.Height);

                        TextRenderer.DrawText(e.Graphics, splited1, normalFont, normalRect1, ForeColor, BackColor);
                        TextRenderer.DrawText(e.Graphics, HighlightText, boldFont, boldRect, HighlightForeColor, HighlightBackColor);
                        TextRenderer.DrawText(e.Graphics, splited2, normalFont, normalRect2, ForeColor, BackColor);

                        drawPoint.Y += (int)oneLineHeight;
                    }
                    else
                    {
                        TextRenderer.DrawText(e.Graphics, splitedLines[i], Font, new Rectangle(drawPoint, TextRenderer.MeasureText(splitedLines[i], Font)), ForeColor, BackColor);
                        drawPoint.Y += (int)oneLineHeight;
                    }
                }
            }
        }
    }
}
