using DawnNewDay.Compatibility;
using DawnNewDay.Dialogs;
using DawnNewDay.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using Verse;

namespace DawnNewDay
{
    public class DawnText : IDawnWidget, IExposable
    {
        public GUIStyle TextGUIStyle = new(Text.CurFontStyle);

        public string Format = "";

        public string FontFamilyName = "";
        public TextAnchor Anchor = TextAnchor.MiddleCenter;
        public int FontSize = 20;
        public Color TextColor = Color.white;

        public bool Bold = false;
        public bool Italic = false;

        public float OutlineThickness = 1f;
        public Color OutlineColor = Color.black;

        private static readonly Regex m_WholeColorTagRegex = new(@"</?color[^<>]*>", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Vector2[] m_OutlineDirections =
        [
            new(-1, -1), new(0, -1), new(1, -1),
            new(-1, 0), new(1, 0),
            new(-1, 1), new(0, 1), new(1, 1)
        ];

        public DawnText()
        {
            TextGUIStyle.font = null;
            TextGUIStyle.richText = true;
        }

        public DawnText(string format, int fontSize, bool bold, bool italic, float outlineThickness = 1f)
        {
            TextGUIStyle.font = null;
            TextGUIStyle.richText = true;

            Format = format;
            FontSize = fontSize;
            Bold = bold;
            Italic = italic;

            OutlineThickness = outlineThickness;
        }

        public void DoContents(Listing_Standard listing, float scale)
        {
            try
            {
                listing.Label(DawnTranslation.Format.TextFormat);
                Format = listing.TextEntry(Format, 3);

                listing.Gap();

                Rect hintsRect = listing.GetRect(DawnData.TinyRowHeight);
                float iconSize = hintsRect.height;

                Rect formatHintsRect = new(hintsRect.position, new(iconSize, iconSize));
                if (Widgets.ButtonImage(formatHintsRect.ContractedBy(4f), DawnData.CurlyBrackets, true, DawnTranslation.Format.Tokens.Title))
                {
                    var hints = DawnTranslation.Format.Tokens.Entries;
                    if (ModernNotifications.Present)
                        hints.AddRange(DawnTranslation.Compatibility.ModernNotifications.Tokens.Entries);

                    Find.WindowStack.Add(new Dialog_Hint(DawnTranslation.Format.Tokens.Title, hints));
                }

                Rect richHintsRect = new(formatHintsRect.xMax + (iconSize / 2f), hintsRect.y, iconSize, iconSize);
                if (Widgets.ButtonImage(richHintsRect.ContractedBy(4f), DawnData.AngleBrackets, true, DawnTranslation.Format.RichText.Title))
                    Find.WindowStack.Add(new Dialog_Hint(DawnTranslation.Format.RichText.Title, DawnTranslation.Format.RichText.Entries));

                Rect presetsRect = new(richHintsRect.xMax + (iconSize / 2f), hintsRect.y, iconSize, iconSize);
                if (Widgets.ButtonImage(presetsRect.ContractedBy(4f), DawnData.SquareBrackets, true, DawnTranslation.Format.Presets.Title))
                {
                    var presets = DawnTranslation.Format.Presets.Entries;
                    if (ModernNotifications.Present)
                        presets.AddRange(DawnTranslation.Compatibility.ModernNotifications.Presets.Entries);

                    Find.WindowStack.Add(new Dialog_Hint(DawnTranslation.Format.Presets.Title, presets));
                }

                listing.Gap(24f);

                if (listing.ButtonText($"{DawnTranslation.OverlayWidget.Text.FontFamily} ({FontFamilyName.Fallback(DawnTranslation.OverlayWidget.Text.DefaultFont)})"))
                {
                    Find.WindowStack.Add(new Dialog_ChooseFontFamily(fontName =>
                    {
                        if (FontFamilyName == fontName)
                            return;

                        FontFamilyName = fontName != DawnTranslation.OverlayWidget.Text.DefaultFont ? fontName : "";
                        UpdateFontFamily();
                    }, FontFamilyName));
                }

                if (listing.ButtonText(Anchor.ToString()))
                {
                    var anchorModes = SettingsHelper.CreateFloatMenu(Enum.GetValues(typeof(TextAnchor)).Cast<TextAnchor>(),
                        anchor => new(anchor.ToString(), () => Anchor = anchor));
                    Find.WindowStack.Add(anchorModes);
                }

                FontSize = Mathf.CeilToInt(listing.SliderLabeled($"{DawnTranslation.OverlayWidget.Text.FontSize} ({FontSize})", FontSize, 0f, 256f, 0.35f));
                OutlineThickness = SettingsHelper.SnapToStep(listing.SliderLabeled($"{DawnTranslation.OverlayWidget.Text.OutlineThickness} ({OutlineThickness})", OutlineThickness, 0f, 1.5f, 0.35f), 0.25f);

                listing.CheckboxLabeled(DawnTranslation.OverlayWidget.Text.Bold, ref Bold);
                listing.CheckboxLabeled(DawnTranslation.OverlayWidget.Text.Italic, ref Italic);

                listing.LabeledRadioColorPresets(ref TextColor, DawnTranslation.OverlayWidget.Text.Color);
                listing.LabeledRadioColorPresets(ref OutlineColor, DawnTranslation.OverlayWidget.Text.OutlineColor);

                ApplyToGUIStyle(scale);
            }
            catch (Exception exception)
            {
                DawnData.Exception(exception);
            }
        }

        public void Draw(Rect rect, (string Text, string Outline) label, float scale)
        {
            if (OutlineThickness > 0f)
                DrawOutline(rect, label.Outline, scale);

            SettingsHelper.WithContentColor(TextColor, () => GUI.Label(rect, label.Text, TextGUIStyle));
        }

        private void DrawOutline(Rect rect, string text, float scale)
        {
            float scaledThickness = OutlineThickness * scale;
            bool useInnerOutline = scaledThickness > 2f;

            void DrawOutlineText(Vector2 offset) => GUI.Label(new Rect(rect.position + offset, rect.size), text, TextGUIStyle);

            SettingsHelper.WithContentColor(OutlineColor, delegate
            {
                foreach (Vector2 direction in m_OutlineDirections)
                {
                    Vector2 offset = scaledThickness * direction;
                    DrawOutlineText(offset);

                    if (useInnerOutline)
                        DrawOutlineText(offset / 2f);
                }
            });
        }

        public void ApplyToGUIStyle(float scale)
        {
            if (TextGUIStyle == null)
                return;

            TextGUIStyle.alignment = Anchor;
            TextGUIStyle.fontSize = Mathf.CeilToInt(FontSize * scale);
            TextGUIStyle.normal.textColor = TextColor;
            TextGUIStyle.fontStyle = SettingsHelper.MapFontStyle(Bold, Italic);
        }

        public void UpdateFontFamily()
        {
            if (TextGUIStyle == null)
                return;

            try
            {
                if (TextGUIStyle.font != null)
                    UnityEngine.Object.Destroy(TextGUIStyle.font);

                if (FontFamilyName.NullOrEmpty())
                {
                    TextGUIStyle.font = null;
                    return;
                }

                TextGUIStyle.font = Font.CreateDynamicFontFromOSFont(FontFamilyName, 16);
            }
            catch (Exception exception)
            {
                DawnData.Exception(exception);
            }
        }

        public static string LabelTextToOutline(string text) => m_WholeColorTagRegex.Replace(text, "");

        public Vector2 CalcSize(string text)
        {
            if (text.NullOrEmpty())
                return Vector2.zero;

            return TextGUIStyle.CalcSize(new GUIContent(text));
        }

        public void ExposeData()
        {
            TextGUIStyle ??= new GUIStyle(Text.CurFontStyle);

            Scribe_Values.Look(ref Format, "Format", "");

            Scribe_Values.Look(ref FontFamilyName, "FontFamilyName", "");
            Scribe_Values.Look(ref Anchor, "Anchor", TextAnchor.MiddleCenter);
            Scribe_Values.Look(ref FontSize, "FontSize", 20);
            Scribe_Values.Look(ref TextColor, "TextColor", Color.white);

            Scribe_Values.Look(ref Bold, "Bold", false);
            Scribe_Values.Look(ref Italic, "Italic", false);

            Scribe_Values.Look(ref OutlineThickness, "OutlineThickness", 1f);
            Scribe_Values.Look(ref OutlineColor, "OutlineColor", Color.black);
        }
    }
}
