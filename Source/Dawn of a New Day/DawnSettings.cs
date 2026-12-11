using DawnNewDay.Compatibility;
using DawnNewDay.Dialogs;
using DawnNewDay.Utils;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace DawnNewDay
{
    public class DawnSettings : ModSettings
    {
        #region Header

        public bool Enabled = DawnDefault.Enabled;
        public bool ScreenshotMode = DawnDefault.ScreenshotMode;

        private bool m_ShowExample = false;
        public bool ConsumeShowExample
        {
            get
            {
                if (m_ShowExample)
                {
                    m_ShowExample = false;
                    return true;
                }
                return false;
            }
        }

        #endregion

        #region Appearance Section

        private bool m_AppearanceSection = false;

        public bool ShowHighlight = DawnDefault.ShowHighlight;

        public float Scale = DawnDefault.Scale;
        public Vector2 Offset = DawnDefault.Offset;
        public Vector2 FinalOffset => Offset * new Vector2(UI.screenWidth, UI.screenHeight);

        #endregion

        #region Duration Section

        private bool m_DurationSection = false;

        public float DisplayDurationSeconds = DawnDefault.DisplayDurationSeconds;
        public float FadeInDurationSeconds = DawnDefault.FadeInDurationSeconds;
        public float FadeOutDurationSeconds = DawnDefault.FadeOutDurationSeconds;

        #endregion

        #region Overlay Widget Section

        private bool m_TextSection = false;

        private int m_OverlayWidgetsReorderableID = -1;
        public List<IDawnWidget> OverlayWidgets = DawnDefault.OverlayWidgets;
        public IEnumerable<T> TWidgets<T>() => OverlayWidgets.Where(widget => widget is T).Cast<T>();

        private const float m_OverlayWidgetsRowHeight = DawnData.MediumRowHeight;

        private FormatContext m_FormatContext;
        private readonly Dictionary<DawnText, (string Label, float Scale)> m_CachedLabels = [];

        private readonly Dictionary<string, string> m_BackupFormatTexts = [];
        private readonly List<string> m_RemovedFormatTexts = [];

        #region Legacy

        public string Legacy_UpperTextFormat = null;
        public string Legacy_BottomTextFormat = null;
        public string Legacy_SubtitleTextFormat = null;

        #endregion

        #endregion

        #region Sound Section

        private bool m_SoundSection = false;

        public bool SoundEnabled = DawnDefault.SoundEnabled;

        private string m_SoundDefName = DawnData.DefaultSoundDefName;

        public SoundDef Sound => DefDatabase<SoundDef>.GetNamedSilentFail(m_SoundDefName) ?? DefDatabase<SoundDef>.GetNamedSilentFail(DawnData.DefaultSoundDefName);

        public float SoundVolume = DawnDefault.SoundVolume;
        public float SoundPitch = DawnDefault.SoundPitch;

        #endregion

        #region Extra Section

        private bool m_ExtraSection = false;

        public bool StartsAtZero = DawnDefault.StartsAtZero;
        public int ShowEveryXDays = DawnDefault.ShowEveryXDays;
        public int TriggerHour = DawnDefault.TriggerHour;

        public bool SilentFormatError = DawnDefault.SilentFormatError;

        #endregion

        #region Compatibility Section

        private bool m_CompatibilitySection = false;

        #region Modern Notifications Section

        private bool m_MN_CompatibilitySection = false;

        private bool m_MN_ExcludeOccasionSection = false;

        public Dictionary<string, bool> MN_ExcludeOccasionCategory = DawnDefault.MN_ExcludeOccasionCategory;

        #endregion

        #endregion

        #region Buffers

        private string m_DisplayDurationBuffer;
        private string m_FadeInDurationBuffer;
        private string m_FadeOutDurationBuffer;

        private string m_ShowEveryXDaysBuffer;

        #endregion

        private Vector2 m_ScrollPosition = Vector2.zero;
        private float m_CachedScrollViewHeight = 0f;

        public void OnceOpen()
        {
            UpdateText();
            UpdateBackups();
        }

        public void EveryOpen()
        {
            UpdateTextPreviewLabels();
        }

        public void DoWindowContents(Rect canva)
        {
            canva = canva.MiddlePart(1f, 0.95f);

            Listing_Standard listing = new() { maxOneColumn = true };
            try
            {
                listing.Begin(canva);

                ShowHeader(listing);

                listing.GapLine();

                listing.End();

                float headerHeight = listing.CurHeight;

                Rect outRect = new(canva.x, canva.y + headerHeight, canva.width, canva.height - headerHeight);
                Rect viewRect = new(0f, 0f, outRect.width - 32f, Mathf.Max(outRect.height, m_CachedScrollViewHeight));
                Widgets.BeginScrollView(outRect, ref m_ScrollPosition, viewRect);

                listing.Begin(viewRect);

                if (listing.SectionButton(DawnTranslation.Appearance.Title, ref m_AppearanceSection, false))
                    listing.Indented(() => ShowAppearanceSection(listing));

                if (listing.SectionButton(DawnTranslation.Duration.Title, ref m_DurationSection))
                    listing.Indented(() => ShowDurationSection(listing));

                if (listing.SectionButton(DawnTranslation.OverlayWidget.Title, ref m_TextSection))
                    listing.Indented(() => ShowOverlayWidgetSection(listing));

                if (listing.SectionButton(DawnTranslation.Sound.Title, ref m_SoundSection))
                    listing.Indented(() => ShowSoundSection(listing));

                if (listing.SectionButton(DawnTranslation.Extra.Title, ref m_ExtraSection))
                    listing.Indented(() => ShowExtraSection(listing));

                if (listing.SectionButton(DawnTranslation.Compatibility.Title, ref m_CompatibilitySection))
                    listing.Indented(() => ShowCompatibilitySection(listing));

                listing.GapLine();
            }
            catch (Exception exception)
            {
                DawnData.Exception(exception);
            }
            finally
            {
                m_CachedScrollViewHeight = listing.CurHeight + (canva.height * 0.2f);

                listing.End();

                Widgets.EndScrollView();
            }
        }

        private void ShowHeader(Listing_Standard listing)
        {
            listing.CheckboxLabeled(DawnTranslation.Header.Enabled, ref Enabled);
            listing.CheckboxLabeled(DawnTranslation.Header.ScreenshotMode, ref ScreenshotMode, DawnTranslation.Header.ScreenshotMode.Tooltip);

            listing.Gap();

            if (listing.ButtonText(DawnTranslation.Header.ShowExample))
            {
                Messages.Message(DawnTranslation.Header.ShowExampleMessage, MessageTypeDefOf.PositiveEvent, false);
                m_ShowExample = true;
            }
        }

        private void ShowAppearanceSection(Listing_Standard listing)
        {
            listing.CheckboxLabeled(DawnTranslation.Appearance.ShowHighlight, ref ShowHighlight);

            listing.Gap();

            if (listing.ButtonText($"{DawnTranslation.Appearance.Scale}: {Scale}x"))
            {
                var scaleModes = SettingsHelper.CreateFloatMenu(DawnData.ScalePresets, scale => new($"{scale}x", () => Scale = scale));
                Find.WindowStack.Add(scaleModes);
            }

            if (listing.ButtonText(DawnTranslation.Appearance.OffsetPresets.Title))
            {
                var offsetPresets = SettingsHelper.CreateFloatMenu(DawnTranslation.Appearance.OffsetPresets.Options, item => new(item.Name, () =>
                    Offset = item.Preset));
                Find.WindowStack.Add(offsetPresets);
            }

            Offset.x = SettingsHelper.SnapToStep(listing.SliderLabeled($"{DawnTranslation.Appearance.Offset} X ({Offset.x.ToStringPercent()})", Offset.x, 0f, 1f, 0.25f), 0.01f);
            Offset.y = SettingsHelper.SnapToStep(listing.SliderLabeled($"{DawnTranslation.Appearance.Offset} Y ({Offset.y.ToStringPercent()})", Offset.y, 0f, 1f, 0.25f), 0.01f);
        }

        private void ShowDurationSection(Listing_Standard listing)
        {
            listing.LabeledTextFieldNumeric($"{DawnTranslation.Duration.Display} (seconds)", ref DisplayDurationSeconds, ref m_DisplayDurationBuffer, 0f, 120f);
            listing.LabeledTextFieldNumeric($"{DawnTranslation.Duration.FadeIn} (seconds)", ref FadeInDurationSeconds, ref m_FadeInDurationBuffer, 0f, DisplayDurationSeconds);
            listing.LabeledTextFieldNumeric($"{DawnTranslation.Duration.FadeOut} (seconds)", ref FadeOutDurationSeconds, ref m_FadeOutDurationBuffer, 0f, DisplayDurationSeconds);
        }

        private void ShowOverlayWidgetSection(Listing_Standard listing)
        {
            Rect listRect = listing.GetRect(m_OverlayWidgetsRowHeight * OverlayWidgets.Count);

            if (Event.current.type == EventType.Repaint)
            {
                m_OverlayWidgetsReorderableID = ReorderableWidget.NewGroup((fromIndex, toIndex) =>
                    {
                        var item = OverlayWidgets[fromIndex];
                        OverlayWidgets.Insert(toIndex, item);
                        OverlayWidgets.RemoveAt((fromIndex < toIndex) ? fromIndex : (fromIndex + 1));
                    }, ReorderableDirection.Vertical, listRect);
            }

            for (int i = 0; i < OverlayWidgets.Count; i++)
                ShowOverlayWidgetEntry(listRect, OverlayWidgets[i], i, m_OverlayWidgetsRowHeight);

            listing.Gap();

            Rect rowRect = listing.GetRect(DawnData.TinyRowHeight);
            float iconSize = rowRect.height;

            Rect addRect = new(rowRect.position, new(iconSize, iconSize));
            if (Widgets.ButtonImage(addRect.ExpandedBy(4f), TexButton.Add))
            {
                var addMenu = new FloatMenu([
                    new(DawnTranslation.OverlayWidget.Text.Title, delegate
                    {
                        OverlayWidgets.Add(new DawnText());
                        UpdateTextPreviewLabels();
                    }),
                    new(DawnTranslation.OverlayWidget.Separator.Title, () => OverlayWidgets.Add(new DawnSeparator()))
                    ]);
                Find.WindowStack.Add(addMenu);
            }

            Rect resetRect = new(rowRect.xMax - iconSize, rowRect.y, iconSize, iconSize);
            if (Widgets.ButtonImage(resetRect.ContractedBy(4f), TexButton.HotReloadDefs))
            {
                Find.WindowStack.Add(new Dialog_Confirm(DawnTranslation.OverlayWidget.ResetWarning, delegate
                    {
                        static IEnumerable<string> SelectTextFormat(List<IDawnWidget> list) =>
                            list.Where(widget => widget is DawnText).Select(widget => ((DawnText)widget).Format)
                            .Where(format => !format.NullOrEmpty());

                        m_RemovedFormatTexts.AddRange(SelectTextFormat(OverlayWidgets)
                            .Where(text => !SelectTextFormat(DawnDefault.OverlayWidgets).Contains(text)));

                        OverlayWidgets = DawnDefault.OverlayWidgets;

                        UpdateTextPreviewLabels();
                        UpdateBackups();
                    }));
            }

            Rect backupRect = new(resetRect.x - iconSize, rowRect.y, iconSize, iconSize);
            if (Widgets.ButtonImage(backupRect.ContractedBy(4f), TexButton.Save, true, DawnTranslation.OverlayWidget.Backup.Title))
            {
                UpdateBackups();
                Find.WindowStack.Add(new Dialog_Hint(DawnTranslation.OverlayWidget.Backup.Title, m_BackupFormatTexts));
            }

            if (!m_BackupFormatTexts.NullOrEmpty())
            {
                SettingsHelper.WithColor(Color.yellow, () => Widgets.DrawBox(backupRect));

                SettingsHelper.WithContentColor(Color.gray, () => SettingsHelper.WithFontStyle(FontStyle.Italic,
                    () => listing.Label(DawnTranslation.OverlayWidget.Backup.Warning(m_BackupFormatTexts.Count))));
            }
        }

        private void ShowOverlayWidgetEntry(Rect listRect, IDawnWidget widget, int index, float rowHeight)
        {
            if (widget == null)
            {
                OverlayWidgets.Remove(widget);
                return;
            }

            Rect rowRect = new(listRect.x, listRect.y + (index * rowHeight), listRect.width, rowHeight);

            Rect dragRect = new(rowRect.position, new(rowHeight, rowHeight));
            if (Event.current.type != EventType.MouseDown || Mouse.IsOver(dragRect))
                ReorderableWidget.Reorderable(m_OverlayWidgetsReorderableID, rowRect);
            Widgets.ButtonImage(dragRect.ContractedBy(4f), TexButton.DragHash);

            Rect indexRect = new(dragRect.xMax, rowRect.y, rowHeight, rowHeight);
            SettingsHelper.WithAnchor(TextAnchor.MiddleLeft, () => Widgets.Label(indexRect, index.ToString()));

            Rect deleteRect = new(rowRect.xMax - rowHeight, rowRect.y, rowHeight, rowHeight);
            void ShowDeleteButton(Action onPressed)
            {
                if (Widgets.ButtonImage(deleteRect.ContractedBy(4f), TexButton.Delete))
                    onPressed();
            }

            Rect editRect = new(deleteRect.x - rowHeight - 10f, rowRect.y, rowHeight, rowHeight);
            void ShowEditButton(Action onPressed)
            {
                if (Widgets.ButtonImage(editRect.ContractedBy(4f), TexButton.Rename))
                    onPressed();
            }

            Rect previewRect = new(indexRect.xMax, rowRect.y, editRect.x - indexRect.xMax, rowHeight);

            string FormatDeleteMessage(string label, int index) => $"{DawnTranslation.OverlayWidget.DeleteWarning}: {label}\n\n(N° {index:D2})";

            switch (widget)
            {
                case DawnText text:
                    (string label, float scale) = m_CachedLabels.TryGetValue(text, new("", 1f));
                    DrawPreviewText(previewRect, text, label, scale);

                    ShowEditButton(() => Find.WindowStack.Add(new Dialog_EditText(text, index, Scale, m_FormatContext)));
                    ShowDeleteButton(delegate
                    {
                        string message = $"{FormatDeleteMessage(DawnTranslation.OverlayWidget.Text.Title, index)} ~ {label.StripTags()}";
                        Find.WindowStack.Add(new Dialog_Confirm(message, delegate
                            {
                                if (!text.Format.NullOrEmpty() && !DawnDefault.OverlayWidgets.Contains(text))
                                    m_RemovedFormatTexts.Add(text.Format);

                                OverlayWidgets.Remove(text);
                                UpdateTextPreviewLabels();
                                UpdateBackups();
                            }));
                    });
                    break;
                case DawnSeparator separator:
                    Rect drawRect = separator.CalcDrawRect(separator.CalcFullRect(previewRect.y, previewRect.width, 0f), 0f);
                    separator.Draw(new(previewRect.x + drawRect.x, drawRect.y + previewRect.height / 3f, drawRect.width, drawRect.height));

                    ShowEditButton(() => Find.WindowStack.Add(new Dialog_EditSeparator(separator)));
                    ShowDeleteButton(delegate
                    {
                        string message = FormatDeleteMessage(DawnTranslation.OverlayWidget.Separator.Title, index);
                        Find.WindowStack.Add(new Dialog_Confirm(message, () => OverlayWidgets.Remove(separator)));
                    });
                    break;

                default:
                    break;
            }
        }

        private void ShowSoundSection(Listing_Standard listing)
        {
            listing.CheckboxLabeled(DawnTranslation.Sound.Enabled, ref SoundEnabled);

            listing.Gap();

            if (listing.ButtonText($"{DawnTranslation.Sound.Choose} ({m_SoundDefName})"))
                Find.WindowStack.Add(new Dialog_ChooseSound(soundDefName => m_SoundDefName = soundDefName, m_SoundDefName));

            SoundVolume = SettingsHelper.SnapToStep(listing.SliderLabeled($"{DawnTranslation.Sound.Volume} ({SoundVolume.ToStringPercent()})", SoundVolume, 0.01f, 2f), 0.01f);
            SoundPitch = SettingsHelper.SnapToStep(listing.SliderLabeled($"{DawnTranslation.Sound.Pitch} ({SoundPitch.ToStringPercent()})", SoundPitch, 0.01f, 2f), 0.01f);
        }

        private void ShowExtraSection(Listing_Standard listing)
        {
            bool beforeBuffer;

            beforeBuffer = StartsAtZero;
            listing.CheckboxLabeled(DawnTranslation.Extra.StartsAtZero, ref StartsAtZero, DawnTranslation.Extra.StartsAtZero.Tooltip);
            if (beforeBuffer != StartsAtZero)
                UpdateTextPreviewLabels();

            listing.Gap();

            listing.Tooltip(() => listing.LabeledTextFieldNumeric(DawnTranslation.Extra.ShowEveryXDays, ref ShowEveryXDays, ref m_ShowEveryXDaysBuffer, 1f, 1200f), DawnTranslation.Extra.ShowEveryXDays.Tooltip);
            listing.Tooltip(() => TriggerHour = Mathf.CeilToInt(listing.SliderLabeled($"{DawnTranslation.Extra.TriggerHour} ({TriggerHour:00}h)", TriggerHour, 0f, 23f, 0.35f)), DawnTranslation.Extra.TriggerHour.Tooltip);

            listing.Gap();

            listing.CheckboxLabeled(DawnTranslation.Extra.SilentFormatError, ref SilentFormatError, DawnTranslation.Extra.SilentFormatError.Tooltip);
            if (beforeBuffer != SilentFormatError)
                UpdateTextPreviewLabels();
        }

        private void ShowCompatibilitySection(Listing_Standard listing)
        {
            if (listing.SectionButton(DawnTranslation.Compatibility.ModernNotifications.ModName, ref m_MN_CompatibilitySection, false))
                listing.Indented(() => ShowMNCompatibilitySection(listing));
        }

        private void ShowMNCompatibilitySection(Listing_Standard listing)
        {
            if (!ModernNotifications.Present)
            {
                SettingsHelper.WithContentColor(Color.grey, () => listing.Label(DawnTranslation.Compatibility.ModIncompatibility));
                return;
            }

            Rect addRect = listing.GetRect(DawnData.TinyRowHeight);

            void AddTextWidget(string format)
            {
                OverlayWidgets.Add(new DawnText(format, 20, false, false));
                UpdateTextPreviewLabels();
                Messages.Message(DawnTranslation.OverlayWidget.TextAdded, MessageTypeDefOf.PositiveEvent, false);
            }

            Rect reminderRect = addRect.LeftPart(0.475f);
            if (Widgets.ButtonText(reminderRect, DawnTranslation.Compatibility.ModernNotifications.AddReminderText))
                AddTextWidget(DawnDefault.MN_ReminderTextFormat);

            Rect occasionRect = addRect.RightPart(0.475f);
            if (Widgets.ButtonText(occasionRect, DawnTranslation.Compatibility.ModernNotifications.AddOccasionText))
                AddTextWidget(DawnDefault.MN_OccasionTextFormat);

            listing.Gap();

            Rect hintsRect = listing.GetRect(DawnData.TinyRowHeight);
            float iconSize = hintsRect.height;

            Rect formatHintsRect = new(hintsRect.position, new(iconSize, iconSize));
            if (Widgets.ButtonImage(formatHintsRect.ContractedBy(2f), DawnData.CurlyBracketsMN))
                Find.WindowStack.Add(new Dialog_Hint(DawnTranslation.Format.Tokens.Title,
                    DawnTranslation.Compatibility.ModernNotifications.Tokens.Entries));

            Rect presetsRect = new(formatHintsRect.xMax + iconSize / 2f, hintsRect.y, iconSize, iconSize);
            if (Widgets.ButtonImage(presetsRect.ContractedBy(2f), DawnData.SquareBracketsMN))
                Find.WindowStack.Add(new Dialog_Hint(DawnTranslation.Compatibility.ModernNotifications.Presets.Title,
                    DawnTranslation.Compatibility.ModernNotifications.Presets.Entries));

            listing.Gap();

            if (listing.SectionButton(DawnTranslation.Compatibility.ModernNotifications.ExcludeOccasions, ref m_MN_ExcludeOccasionSection, false))
                listing.Indented(() => listing.LabeledCheckboxTable(ModernNotificationUtility.OccasionCategories, ref MN_ExcludeOccasionCategory));
        }

        public void DrawPreviewText(Rect previewRect, DawnText text, string label, float scale)
        {
            if (label.All(char.IsWhiteSpace) && text.Format.ToLower().Contains("<if"))
            {
                SettingsHelper.WithContentColor(Color.grey,
                    () => SettingsHelper.WithAnchor(TextAnchor.MiddleCenter,
                    () => SettingsHelper.WithFontStyle(FontStyle.Italic,
                    () => Widgets.Label(previewRect, $"[{DawnTranslation.OverlayWidget.BlankPreviewWarning}]"))));
            }
            else
            {
                text.ApplyToGUIStyle(scale);
                text.Draw(previewRect, (label, DawnText.LabelTextToOutline(label)), scale);
                text.ApplyToGUIStyle(Scale);
            }
        }

        public void UpdateTextPreviewLabels()
        {
            m_FormatContext = new DawnFormatter(Current.Game).CreateFormatContext(StartsAtZero);
            m_CachedLabels.Clear();
            for (int i = 0; i < OverlayWidgets.Count; i++)
            {
                if (OverlayWidgets.ElementAt(i) is not DawnText text)
                    continue;

                string label = m_FormatContext.FormatText(text.Format, i, 1f);

                float textHeight = m_OverlayWidgetsRowHeight * (label.Count(c => c.Equals('\n')) + 1);
                float textScale = textHeight <= m_OverlayWidgetsRowHeight ? 1f : m_OverlayWidgetsRowHeight / textHeight;

                label = m_FormatContext.FormatText(text.Format, i, textScale);
                m_CachedLabels.Add(text, new(label, textScale));
            }
        }

        public void UpdateText()
        {
            foreach (DawnText text in TWidgets<DawnText>())
            {
                text.UpdateFontFamily();
                text.ApplyToGUIStyle(Scale);
            }
        }

        private void UpdateBackups()
        {
            m_BackupFormatTexts.Clear();
            void TryAddBackup(string format, string label, bool legacy)
            {
                string legacyStr = legacy ? $"({DawnTranslation.Misc.Legacy}) " : string.Empty;
                if (!format.NullOrEmpty())
                    m_BackupFormatTexts.TryAdd(format, $"{legacyStr} {label}");
            }

            TryAddBackup(Legacy_UpperTextFormat, DawnTranslation.Format.UpperTextFormat, true);
            TryAddBackup(Legacy_BottomTextFormat, DawnTranslation.Format.BottomTextFormat, true);
            TryAddBackup(Legacy_SubtitleTextFormat, DawnTranslation.Format.SubtitleTextFormat, true);

            for (int i = 0; i < m_RemovedFormatTexts.Count; i++)
                TryAddBackup(m_RemovedFormatTexts[i], DawnTranslation.OverlayWidget.Backup.Description(i), false);

        }

        public override void ExposeData()
        {
            try
            {
                #region Header

                Scribe_Values.Look(ref Enabled, "Enabled", DawnDefault.Enabled);
                Scribe_Values.Look(ref ScreenshotMode, "ScreenshotMode", DawnDefault.ScreenshotMode);

                #endregion

                #region Appearance Section

                Scribe_Values.Look(ref ShowHighlight, "ShowHighlight", DawnDefault.ShowHighlight);

                Scribe_Values.Look(ref Scale, "TextScale", DawnDefault.Scale);
                Scribe_Values.Look(ref Offset, "OffsetPercentage", DawnDefault.Offset);

                #endregion

                #region Duration Section

                Scribe_Values.Look(ref DisplayDurationSeconds, "DisplayDurationSeconds", DawnDefault.DisplayDurationSeconds);
                Scribe_Values.Look(ref FadeInDurationSeconds, "FadeInDurationSeconds", DawnDefault.FadeInDurationSeconds);
                Scribe_Values.Look(ref FadeOutDurationSeconds, "FadeOutDurationSeconds", DawnDefault.FadeOutDurationSeconds);

                #endregion

                #region Overlay Widget Section

                Scribe_Values.Look(ref Legacy_UpperTextFormat, "UpperTextFormat1", null);
                Scribe_Values.Look(ref Legacy_BottomTextFormat, "BottomTextFormat1", null);
                Scribe_Values.Look(ref Legacy_SubtitleTextFormat, "SubtitleTextFormat", null);

                Scribe_Collections.Look(ref OverlayWidgets, "OverlayWidgets", LookMode.Deep);

                if (Scribe.mode == LoadSaveMode.PostLoadInit || Scribe.mode == LoadSaveMode.LoadingVars)
                    OverlayWidgets ??= DawnDefault.OverlayWidgets;

                #endregion

                #region Sound Section

                Scribe_Values.Look(ref SoundEnabled, "SoundEnabled", DawnDefault.SoundEnabled);
                Scribe_Values.Look(ref m_SoundDefName, "SoundDefName", DawnData.DefaultSoundDefName);

                Scribe_Values.Look(ref SoundVolume, "SoundVolume", DawnDefault.SoundVolume);
                Scribe_Values.Look(ref SoundPitch, "SoundPitch", DawnDefault.SoundPitch);

                #endregion

                #region Extra Section

                Scribe_Values.Look(ref StartsAtZero, "StartsAtZero", DawnDefault.StartsAtZero);
                Scribe_Values.Look(ref ShowEveryXDays, "ShowEveryXDays", DawnDefault.ShowEveryXDays);
                Scribe_Values.Look(ref TriggerHour, "TriggerHour", DawnDefault.TriggerHour);
                Scribe_Values.Look(ref SilentFormatError, "SilentFormatError", DawnDefault.SilentFormatError);

                #endregion

                #region Compatibility Section

                #region Modern Notifications Section

                Scribe_Collections.Look(ref MN_ExcludeOccasionCategory, "MN_ExcludeOccasionCategory");

                #endregion

                #endregion
            }
            catch (Exception exception)
            {
                DawnData.Exception(exception);
            }
        }
    }
}
