using JetBrains.Annotations;
using RimWorld;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace DawnNewDay
{
    [StaticConstructorOnStartup]
    public static class DawnTranslation
    {
        public readonly static string DawnKey = "DawnNewDay";

        public static TaggedString DawnTranslate(string key) => $"{DawnKey}.{key}".Translate();
        public static TaggedString DawnTranslate(string key, params NamedArgument[] args) => $"{DawnKey}.{key}".Translate(args);

        public readonly struct Entry(string key)
        {
            private readonly string Key { get; } = key;

            public readonly string Label => DawnTranslate(Key);
            public readonly string Tooltip => DawnTranslate($"{Key}.Tooltip");

            public static implicit operator string(Entry entry) => entry.Label;
            public override string ToString() => Label;
        }

        public static class Misc
        {
            public static string Legacy => DawnTranslate("Misc.Legacy");
        }

        public static class Header
        {
            public static string Enabled => DawnTranslate("Header.Enabled");
            public static readonly Entry ScreenshotMode = new("Header.ScreenshotMode");

            public static string ShowExample => DawnTranslate("Header.ShowExample");
            public static string ShowExampleMessage => DawnTranslate("Header.ShowExampleMessage", DawnData.ModName);
        }

        public static class Appearance
        {
            public static string Title => DawnTranslate("Appearance.Title");

            public static string ShowHighlight => DawnTranslate("Appearance.ShowHighlight");
            public static string Scale => DawnTranslate("Appearance.Scale");
            public static string Offset => DawnTranslate("Appearance.Offset");

            public static class OffsetPresets
            {
                public static string Title => DawnTranslate("Appearance.OffsetPresets.Title");

                public static (TaggedString Name, Vector2 Preset)[] Options =>
                [
                    (DawnTranslate("Appearance.OffsetPresets.MiddleTop"), new(0.5f, 0.2f)),
                    (DawnTranslate("Appearance.OffsetPresets.MiddleBottom"), new(0.5f, 0.8f)),
                    (DawnTranslate("Appearance.OffsetPresets.MiddleMiddle"), new(0.5f, 0.5f)),
                    (DawnTranslate("Appearance.OffsetPresets.LeftMiddle"), new(0.2f, 0.5f)),
                    (DawnTranslate("Appearance.OffsetPresets.RightMiddle"), new(0.8f, 0.5f)),
                    (DawnTranslate("Appearance.OffsetPresets.LeftTop"), new(0.2f, 0.2f)),
                    (DawnTranslate("Appearance.OffsetPresets.RightTop"), new(0.8f, 0.2f)),
                    (DawnTranslate("Appearance.OffsetPresets.LeftBottom"), new(0.2f, 0.8f)),
                    (DawnTranslate("Appearance.OffsetPresets.RightBottom"), new(0.8f, 0.8f)),
                ];
            }
        }

        public static class Duration
        {
            public static string Title => DawnTranslate("Duration.Title");

            public static string Display => DawnTranslate("Duration.Display");
            public static string FadeIn => DawnTranslate("Duration.FadeIn");
            public static string FadeOut => DawnTranslate("Duration.FadeOut");
        }

        public static class OverlayWidget
        {
            public static string Title => DawnTranslate("OverlayWidget.Title");

            public static string TextAdded => DawnTranslate("OverlayWidget.TextAdded");
            public static string BlankPreviewWarning => DawnTranslate("OverlayWidget.BlankPreviewWarning");

            public static string ResetWarning => DawnTranslate("OverlayWidget.ResetWarning");
            public static string DeleteWarning => DawnTranslate("OverlayWidget.DeleteWarning");

            public static class Text
            {
                public static string Title => DawnTranslate("OverlayWidget.Text.Title");

                public static string DefaultFont => DawnTranslate("OverlayWidget.Text.DefaultFont");
                public static string FontFamily => DawnTranslate("OverlayWidget.Text.FontFamily");
                public static string FontSize => DawnTranslate("OverlayWidget.Text.FontSize");
                public static string Bold => DawnTranslate("OverlayWidget.Text.Bold");
                public static string Italic => DawnTranslate("OverlayWidget.Text.Italic");
                public static string Color => DawnTranslate("OverlayWidget.Text.Color");
                public static string OutlineThickness => DawnTranslate("OverlayWidget.Text.OutlineThickness");
                public static string OutlineColor => DawnTranslate("OverlayWidget.Text.OutlineColor");
            }

            public static class Separator
            {
                public static string Title => DawnTranslate("OverlayWidget.Separator.Title");

                public static string WidthPercentage => DawnTranslate("OverlayWidget.Separator.WidthPercentage");
                public static string Thickness => DawnTranslate("OverlayWidget.Separator.Thickness");
                public static string Padding => DawnTranslate("OverlayWidget.Separator.Padding");
                public static string Color => DawnTranslate("OverlayWidget.Separator.Color");
            }

            public static class Backup
            {
                public static string Title => DawnTranslate("OverlayWidget.Backup.Title");
                public static string Description(int index) => DawnTranslate("OverlayWidget.Backup.Description", index);
                public static string Warning(int count) => DawnTranslate("OverlayWidget.Backup.Warning", count);
            }
        }

        public static class Format
        {
            public static string TextFormat => DawnTranslate("Format.TextFormat");

            public static string UpperTextFormat => DawnTranslate("Format.UpperTextFormat");
            public static string BottomTextFormat => DawnTranslate("Format.BottomTextFormat");
            public static string SubtitleTextFormat => DawnTranslate("Format.SubtitleTextFormat");

            public static class Presets
            {
                public static string Title => DawnTranslate("Format.Presets.Title");

                public static Dictionary<string, string> Entries => new()
                {
                    { "DAY {DAY_SETTLE} <size={FONTSIZE / 2}>{HOUR_D2}:00</size>", DawnTranslate("Format.Presets.DayAndHour") },
                    { "{DAY_QUADRUM_ORDINAL} of {QUADRUM}, {YEAR}", DawnTranslate("Format.Presets.Date") },
                    { "{HOUR_12_D2}:00 {HOUR_12_MERIDIEM}", DawnTranslate("Format.Presets.Hour12Meridiem") },
                    { "<color={TEMPERATURE_COLOR}>{TEMPERATURE}</color>", DawnTranslate("Format.Presets.TemperatureWithColor") },
                    { "{SETTLEMENT} Y{YEAR}, somewhere in the <lower>{BIOME}</lower>", DawnTranslate("Format.Presets.SomewherePlace") },
                    { DawnDefault.UpperTextFormat, DawnTranslate("Format.Presets.UpperFormatDefault") },
                    { DawnDefault.BottomTextFormat, DawnTranslate("Format.Presets.BottomFormatDefault") },
                    { DawnDefault.SubtitleTextFormat, DawnTranslate("Format.Presets.SubtitleFormatDefault") },
                };
            }

            public static class Tokens
            {
                public static string Title => DawnTranslate("Format.Tokens.Title");

                public static Dictionary<string, string> Entries => new()
                {
                    { "{DAY}", DawnTranslate("Format.Tokens.DAY_SETTLE") },
                    { "{DAY_SETTLE}", DawnTranslate("Format.Tokens.DAY_SETTLE") },
                    { "{DAY_QUADRUM}", DawnTranslate("Format.Tokens.DAY_QUADRUM") },
                    { "{DAY_SEASON}", DawnTranslate("Format.Tokens.DAY_SEASON") },
                    { "{DAY_YEAR}", DawnTranslate("Format.Tokens.DAY_YEAR") },

                    { "{DAY_QUADRUM_ORDINAL}", DawnTranslate("Format.Tokens.DAY_QUADRUM_ORDINAL") },

                    { "{YEAR}", DawnTranslate("Format.Tokens.YEAR") },
                    { "{YEAR_D2}", DawnTranslate("Format.Tokens.YEAR_D2") },

                    { "{QUADRUM}", DawnTranslate("Format.Tokens.QUADRUM") },
                    { "{SEASON}", DawnTranslate("Format.Tokens.SEASON") },

                    { "{HOUR}", DawnTranslate("Format.Tokens.HOUR") },
                    { "{HOUR_D2}", DawnTranslate("Format.Tokens.HOUR_D2") },

                    { "{HOUR_12}", DawnTranslate("Format.Tokens.HOUR_12") },
                    { "{HOUR_12_D2}", DawnTranslate("Format.Tokens.HOUR_12_D2") },
                    { "{HOUR_12_MERIDIEM}", DawnTranslate("Format.Tokens.HOUR_12_MERIDIEM") },

                    { "{WEATHER}", DawnTranslate("Format.Tokens.WEATHER") },

                    { "{TEMPERATURE}", DawnTranslate("Format.Tokens.TEMPERATURE") },
                    { "{TEMPERATURE_COLOR}", DawnTranslate("Format.Tokens.TEMPERATURE_COLOR") },

                    { "{WORLD}", DawnTranslate("Format.Tokens.WORLD") },
                    { "{BIOME}", DawnTranslate("Format.Tokens.BIOME") },
                    { "{TERRAIN}", DawnTranslate("Format.Tokens.TERRAIN") },

                    { "{ELEVATION}", DawnTranslate("Format.Tokens.ELEVATION") },
                    { "{ELEVATION_KM}", DawnTranslate("Format.Tokens.ELEVATION_KM") },

                    { "{POLLUTION}", DawnTranslate("Format.Tokens.POLLUTION") },

                    { "{CONDITION}", DawnTranslate("Format.Tokens.CONDITION") },

                    { "{FACTION}", DawnTranslate("Format.Tokens.FACTION") },
                    { "{SETTLEMENT}", DawnTranslate("Format.Tokens.SETTLEMENT") },

                    { "{ENDLINE}", DawnTranslate("Format.Tokens.ENDLINE") },

                    { "{FONTSIZE}", DawnTranslate("Format.Tokens.FONTSIZE") },

                    { "{VALUE1 + VALUE2}", DawnTranslate("Format.Operators.Addition") },
                    { "{VALUE1 - VALUE2}", DawnTranslate("Format.Operators.Subtraction") },
                    { "{VALUE1 * VALUE2}", DawnTranslate("Format.Operators.Multiplication") },
                    { "{VALUE1 / VALUE2}", DawnTranslate("Format.Operators.Division") },

                    { "{VALUE1 ] VALUE2}", DawnTranslate("Format.Operators.Greater") },
                    { "{VALUE1 [ VALUE2}", DawnTranslate("Format.Operators.Lesser") },
                    { "{VALUE1 = VALUE2}", DawnTranslate("Format.Operators.Equal") },
                    { "{VALUE1 ! VALUE2}", DawnTranslate("Format.Operators.NotEqual") },
                };
            }

            public static class RichText
            {
                public static string Title => DawnTranslate("Format.RichText.Title");

                public static Dictionary<string, string> Entries => new()
                {
                    { "<color=COLOR_HERE>TEXT_HERE</color>", DawnTranslate("Format.RichText.Color") },
                    { "<color=#RRGGBB_HERE>TEXT_HERE</color>", DawnTranslate("Format.RichText.ColorRGB") },
                    { "<color=#RRGGBBAA_HERE>TEXT_HERE</color>", DawnTranslate("Format.RichText.ColorRGBA") },

                    { "<b>TEXT_HERE</b>", DawnTranslate("Format.RichText.Bold") },
                    { "<i>TEXT_HERE</i>", DawnTranslate("Format.RichText.Italic") },
                    { "<size=FONTSIZE_HERE>TEXT_HERE</size>", DawnTranslate("Format.RichText.FontSize") },

                    { "<title>TEXT_HERE</title>", DawnTranslate("Format.RichText.TitleCase") },
                    { "<upper>TEXT_HERE</upper>", DawnTranslate("Format.RichText.Upper") },
                    { "<lower>TEXT_HERE</lower>", DawnTranslate("Format.RichText.Lower") },

                    { "<ifnotempty=CONTENT_HERE>TEXT_HERE</ifnotempty>", DawnTranslate("Format.RichText.IfNotEmpty") },
                    { "<ifempty=CONTENT_HERE>TEXT_HERE</ifempty>", DawnTranslate("Format.RichText.IfEmpty") },

                    { "<if=CONTENT_HERE>TEXT_HERE</ifempty>", DawnTranslate("Format.RichText.If") },
                };
            }
        }

        public static class Sound
        {
            public static string Title => DawnTranslate("Sound.Title");

            public static string Enabled => DawnTranslate("Sound.Enabled");
            public static string Choose => DawnTranslate("Sound.Choose");

            public static string Volume => DawnTranslate("Sound.Volume");
            public static string Pitch => DawnTranslate("Sound.Pitch");
        }

        public static class Extra
        {
            public static string Title => DawnTranslate("Extra.Title");

            public static readonly Entry StartsAtZero = new("Extra.StartsAtZero");
            public static readonly Entry ShowEveryXDays = new("Extra.ShowEveryXDays");
            public static readonly Entry TriggerHour = new("Extra.TriggerHour");
            public static readonly Entry SilentFormatError = new("Extra.SilentFormatError");
        }

        public static class Compatibility
        {
            public static string Title => DawnTranslate("Compatibility.Title");

            public static string ModIncompatibility => DawnTranslate("Compatibility.ModIncompatibility");

            public static class ModernNotifications
            {
                public const string ModName = "Modern Notifications";

                private static string MN_DawnTranslate(string key) => $"[{ModName}] {DawnTranslate(key)}";

                public static string AddReminderText => DawnTranslate("Compatibility.ModernNotifications.AddReminderText");
                public static string AddOccasionText => DawnTranslate("Compatibility.ModernNotifications.AddOccasionText");
                public static string ExcludeOccasions => DawnTranslate("Compatibility.ModernNotifications.ExcludeOccasions");

                public static class Presets
                {
                    public static string Title => $"[{ModName}] {Format.Presets.Title}";

                    public static Dictionary<string, string> Entries => new()
                    {
                        { "<color={MN_REMINDER_COLOR}>-{MN_REMINDER_REMAINING} Remain-</color>", MN_DawnTranslate("Compatibility.ModernNotifications.Presets.ReminderRemainWithSeverityColor") },
                        { "<color={MN_REMINDER_SEVERITY_COLOR}>-{MN_REMINDER_REMAINING} Remain-</color>", MN_DawnTranslate("Compatibility.ModernNotifications.Presets.ReminderRemainWithTimeColor") },
                        { "<color={MN_OCCASION_REMAINING_COLOR}>-{MN_OCCASION_REMAINING} Remain-</color>", MN_DawnTranslate("Compatibility.ModernNotifications.Presets.OccasionRemainWithTimeColor") },
                        { DawnDefault.MN_ReminderTextFormat, MN_DawnTranslate("Compatibility.ModernNotifications.Presets.ReminderTextFormat") },
                        { DawnDefault.MN_OccasionTextFormat, MN_DawnTranslate("Compatibility.ModernNotifications.Presets.OccasionTextFormat") },
                    };
                }

                public static class Tokens
                {
                    public static Dictionary<string, string> Entries => new()
                    {
                        { "{MN_REMINDER_TITLE}", MN_DawnTranslate("Compatibility.ModernNotifications.Tokens.REMINDER_TITLE") },
                        { "{MN_REMINDER_MESSAGE}", MN_DawnTranslate("Compatibility.ModernNotifications.Tokens.REMINDER_MESSAGE") },
                        { "{MN_REMINDER_DAY_YEAR}", MN_DawnTranslate("Compatibility.ModernNotifications.Tokens.REMINDER_DAY_YEAR") },

                        { "{MN_REMINDER_SEVERITY_COLOR}", MN_DawnTranslate("Compatibility.ModernNotifications.Tokens.REMINDER_SEVERITY_COLOR") },

                        { "{MN_REMINDER_REMAINING}", MN_DawnTranslate("Compatibility.ModernNotifications.Tokens.REMINDER_REMAINING") },
                        { "{MN_REMINDER_REMAINING_DAY}", MN_DawnTranslate("Compatibility.ModernNotifications.Tokens.REMINDER_REMAINING_DAY") },
                        { "{MN_REMINDER_REMAINING_HOUR}", MN_DawnTranslate("Compatibility.ModernNotifications.Tokens.REMINDER_REMAINING_HOUR") },

                        { "{MN_REMINDER_REMAINING_COLOR}", MN_DawnTranslate("Compatibility.ModernNotifications.Tokens.REMINDER_REMAINING_COLOR") },

                        { "{MN_OCCASION_CATEGORY}", MN_DawnTranslate("Compatibility.ModernNotifications.Tokens.OCCASION_CATEGORY") },
                        { "{MN_OCCASION_LABEL}", MN_DawnTranslate("Compatibility.ModernNotifications.Tokens.OCCASION_LABEL") },
                        { "{MN_OCCASION_DETAIL}", MN_DawnTranslate("Compatibility.ModernNotifications.Tokens.OCCASION_DETAIL") },
                        { "{MN_OCCASION_DAY_YEAR}", MN_DawnTranslate("Compatibility.ModernNotifications.Tokens.OCCASION_DAY_YEAR") },

                        { "{MN_OCCASION_REMAINING}", MN_DawnTranslate("Compatibility.ModernNotifications.Tokens.OCCASION_REMAINING") },
                        { "{MN_OCCASION_REMAINING_DAY}", MN_DawnTranslate("Compatibility.ModernNotifications.Tokens.OCCASION_REMAINING_DAY") },
                        { "{MN_OCCASION_REMAINING_HOUR}", MN_DawnTranslate("Compatibility.ModernNotifications.Tokens.OCCASION_REMAINING_HOUR") },

                        { "{MN_OCCASION_REMAINING_COLOR}", MN_DawnTranslate("Compatibility.ModernNotifications.Tokens.OCCASION_REMAINING_COLOR") },
                    };
                }
            }
        }
    }
}
