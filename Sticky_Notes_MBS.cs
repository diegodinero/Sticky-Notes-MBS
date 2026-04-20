using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using TradingPlatform.BusinessLayer;

public class StickyNotesIndicator : Indicator
{
    // Sentence inputs
    [InputParameter("Sentence 1", 0)]
    public string Sentence1 { get; set; } = "First sentence";

    [InputParameter("Sentence 2", 1)]
    public string Sentence2 { get; set; } = "Second sentence";

    [InputParameter("Sentence 3", 2)]
    public string Sentence3 { get; set; } = "Third sentence";

    [InputParameter("Sentence 4", 3)]
    public string Sentence4 { get; set; } = "Fourth sentence";

    [InputParameter("Sentence 5", 4)]
    public string Sentence5 { get; set; } = "Fifth sentence";

    [InputParameter("Sentence 6", 5)]
    public string Sentence6 { get; set; } = "Sixth sentence";

    [InputParameter("Sentence 7", 6)]
    public string Sentence7 { get; set; } = "Seventh sentence";

    [InputParameter("Sentence 8", 7)]
    public string Sentence8 { get; set; } = "Eighth sentence";

    [InputParameter("Sentence 9", 8)]
    public string Sentence9 { get; set; } = "Ninth sentence";

    [InputParameter("Sentence 10", 9)]
    public string Sentence10 { get; set; } = "Tenth sentence";

    [InputParameter("Sentence 11", 10)]
    public string Sentence11 { get; set; } = "Eleventh sentence";

    [InputParameter("Sentence 12", 11)]
    public string Sentence12 { get; set; } = "Twelth sentence";

    [InputParameter("Sentence 13", 12)]
    public string Sentence13 { get; set; } = "Thirteenth sentence";

    [InputParameter("Sentence 14", 13)]
    public string Sentence14 { get; set; } = "Fourteenth sentence";

    [InputParameter("Sentence 15", 14)]
    public string Sentence15 { get; set; } = "Fivteenth sentence";

    // Sticky Note Settings
    [InputParameter("Note Position (X)", 15)]
    public int NotePositionX { get; set; } = 10;

    [InputParameter("Note Position (Y)", 16)]
    public int NotePositionY { get; set; } = 10;

    [InputParameter("Note Background Color", 17)]
    public Color NoteBackgroundColor { get; set; } = Color.FromArgb(230, 185, 5);

    // Font Settings
    public Font TextFont { get; private set; } = new Font("Arial", 12);
    [InputParameter("Font Color", 18)]
    public Color FontColor { get; set; } = Color.Black;

    public StickyNotesIndicator()
    {
        this.Name = "Sticky Notes MBS v2";
        this.Description = "Displays customizable 15 sticky notes on the chart.";
    }

    public override IList<SettingItem> Settings
    {
        get
        {
            var settings = base.Settings;
            var defaultSeparator = settings.FirstOrDefault()?.SeparatorGroup;

            // Add font setting with a high order value to place it at the end
            settings.Add(new SettingItemFont("Note Font", TextFont, 100) { SeparatorGroup = defaultSeparator });
            return settings;
        }

        set
        {
            base.Settings = value;

            if (value.TryGetValue("Note Font", out Font fontItem))
                TextFont = fontItem;
        }
    }


    public override void OnPaintChart(PaintChartEventArgs args)
    {
        base.OnPaintChart(args);

        Graphics graphics = args.Graphics;
        RectangleF clipBounds = graphics.ClipBounds;

        using Brush textBrush = new SolidBrush(FontColor);
        using Brush backgroundBrush = new SolidBrush(NoteBackgroundColor);

        string[] sentences = { Sentence1, Sentence2, Sentence3, Sentence4, Sentence5, Sentence6, Sentence7, Sentence8, Sentence9, Sentence10, Sentence11, Sentence12, Sentence13, Sentence14, Sentence15 };
        string text = string.Join("\n", sentences.Where(s => !string.IsNullOrEmpty(s)));

        SizeF textSize = graphics.MeasureString(text, TextFont);
        RectangleF noteRectangle = new RectangleF(NotePositionX, NotePositionY, textSize.Width + 10, textSize.Height + 10);

        noteRectangle.X = Math.Min(noteRectangle.X, clipBounds.Width - noteRectangle.Width);
        noteRectangle.Y = Math.Min(noteRectangle.Y, clipBounds.Height - noteRectangle.Height);

        graphics.FillRectangle(backgroundBrush, noteRectangle);
        graphics.DrawString(text, TextFont, textBrush, new PointF(noteRectangle.X + 5, noteRectangle.Y + 5));
    }
}
