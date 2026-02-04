using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace JustInCase
{
    public partial class MainForm : Form
    {
        private bool _suppressAutoSwitch;
        private bool _suppressRadioEvent;
        private readonly Stack<string> _undoStack = new Stack<string>();
        private readonly Stack<string> _redoStack = new Stack<string>();
        private readonly Dictionary<Button, Color> _buttonOriginalColors = new Dictionary<Button, Color>();
        private bool _autoSwitchEnabled = true;
        private OperationType _lastOperation = OperationType.None;
        private AppSettings _settings;

        private enum OperationType
        {
            None,
            ProgrammingCase,
            TextFormatting,
            Cleanup
        }

        public MainForm()
        {
            InitializeComponent();
            LoadSettings();
            SetupEventHandlers();
            SetupButtonStyling();
            ApplyTheme();
            RefreshUIState();
        }

        private void LoadSettings()
        {
            _settings = AppSettings.Load();
            _autoSwitchEnabled = _settings.AutoSwitchEnabled;
            ThemeManager.SetTheme(_settings.DarkModeEnabled);
        }

        private void SaveSettings()
        {
            _settings.AutoSwitchEnabled = _autoSwitchEnabled;
            _settings.DarkModeEnabled = ThemeManager.IsDarkMode;
            _settings.Save();
        }

        private void SetupEventHandlers()
        {
            txtInput.TextChanged += TxtInput_TextChanged;
            txtOutput.TextChanged += TxtOutput_TextChanged;
            rbSourceInput.CheckedChanged += RbSourceInput_CheckedChanged;
            rbSourceOutput.CheckedChanged += RbSourceOutput_CheckedChanged;
            KeyPreview = true;
            KeyDown += Form_KeyDown;
        }

        private void SetupButtonStyling()
        {
            var buttonsToStyle = new[]
            {
                btnCamelCase, btnPascalCase, btnSnakeCase, btnKebabCase, btnFlatCase, btnConstantCase, btnDotCase,
                btnUpperCase, btnLowerCase, btnTitleCase, btnSentenceCase, btnAlternateCase, btnInverseCase,
                btnRemovePunctuation, btnRemoveSpecial, btnRemoveLineBreaks, btnRemoveSpaces,
                btnDeleteDigits, btnDeleteText,
                btnUndo, btnRedo, btnCopy, btnSwap,
                btnInputClear, btnInputPaste, btnOutputClear, btnOutputCopy
            };

            foreach (var btn in buttonsToStyle.Where(b => b != null))
            {
                _buttonOriginalColors[btn] = btn.BackColor;
                btn.EnabledChanged += Button_EnabledChanged;
            }
        }

        private void RefreshUIState()
        {
            UpdateSourceHighlight();
            UpdateButtonStates();
            UpdateUndoRedoButtons();
            UpdateAutoSwitchButton();
            UpdateThemeButton();
        }

        #region Theme Methods

        private void ApplyTheme()
        {
            var theme = ThemeManager.CurrentTheme;

            // Form
            BackColor = theme.FormBackground;

            // Panels
            panelTextAreas.BackColor = theme.PanelBackground;
            panelProgramming.BackColor = theme.PanelBackground;
            panelTextFormat.BackColor = theme.PanelBackground;
            panelCleanup.BackColor = theme.PanelBackground;
            panelActions.BackColor = theme.PanelBackground;
            panelInput.BackColor = theme.PanelBackground;
            panelOutput.BackColor = theme.PanelBackground;
            panelMiddle.BackColor = theme.PanelBackground;
            panelInputHeader.BackColor = theme.PanelBackground;
            panelOutputHeader.BackColor = theme.PanelBackground;
            tableTextAreas.BackColor = theme.PanelBackground;

            // Labels
            lblInput.ForeColor = theme.LabelForeground;
            lblOutput.ForeColor = theme.LabelForeground;
            lblProgramming.ForeColor = theme.LabelProgramming;
            lblTextFormat.ForeColor = theme.LabelFormatting;
            lblCleanup.ForeColor = theme.LabelCleanup;
            lblActions.ForeColor = theme.LabelActions;

            // Radio buttons
            rbSourceInput.ForeColor = theme.RadioInputForeground;
            rbSourceInput.BackColor = theme.PanelBackground;
            rbSourceOutput.ForeColor = theme.RadioOutputForeground;
            rbSourceOutput.BackColor = theme.PanelBackground;

            // Status strip
            statusStrip.BackColor = theme.StatusBackground;
            lblStatus.ForeColor = theme.StatusForeground;

            // Text boxes - colors will be set by UpdateSourceHighlight
            txtInput.ForeColor = theme.TextBoxForeground;
            txtOutput.ForeColor = theme.TextBoxForeground;

            UpdateThemeButton();
        }

        private void UpdateThemeButton()
        {
            if (ThemeManager.IsDarkMode)
            {
                btnTheme.Text = "☀ Light";
                btnTheme.BackColor = Color.FromArgb(255, 193, 7);
                btnTheme.ForeColor = Color.Black;
            }
            else
            {
                btnTheme.Text = "🌙 Dark";
                btnTheme.BackColor = Color.FromArgb(52, 58, 64);
                btnTheme.ForeColor = Color.White;
            }
        }

        private void btnTheme_Click(object sender, EventArgs e)
        {
            ThemeManager.SetTheme(!ThemeManager.IsDarkMode);
            ApplyTheme();
            UpdateSourceHighlight();
            SaveSettings();
            UpdateStatus(ThemeManager.IsDarkMode ? "Dark mode enabled" : "Light mode enabled");
        }

        #endregion

        private void Form_KeyDown(object sender, KeyEventArgs e)
        {
            if (!e.Control) return;

            switch (e.KeyCode)
            {
                case Keys.Z:
                    btnUndo_Click(sender, e);
                    e.Handled = true;
                    break;
                case Keys.Y:
                    btnRedo_Click(sender, e);
                    e.Handled = true;
                    break;
                case Keys.V:
                    if (txtInput.Focused || (!txtInput.Focused && !txtOutput.Focused))
                    {
                        btnInputPaste_Click(sender, e);
                        e.Handled = true;
                    }
                    break;
            }
        }

        private void Button_EnabledChanged(object sender, EventArgs e)
        {
            if (!(sender is Button button)) return;

            button.BackColor = button.Enabled && _buttonOriginalColors.TryGetValue(button, out var color)
                ? color
                : ThemeManager.CurrentTheme.ButtonDisabled;
        }

        private void RbSourceInput_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressRadioEvent) return;
            if (!rbSourceInput.Checked) return;

            _suppressRadioEvent = true;
            rbSourceOutput.Checked = false;
            _suppressRadioEvent = false;

            _lastOperation = OperationType.None;
            UpdateSourceHighlight();
            UpdateButtonStates();
            UpdateStatus("Source changed to Input");
        }

        private void RbSourceOutput_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressRadioEvent) return;
            if (!rbSourceOutput.Checked) return;

            _suppressRadioEvent = true;
            rbSourceInput.Checked = false;
            _suppressRadioEvent = false;

            UpdateSourceHighlight();
            UpdateButtonStates();
            UpdateStatus("Source changed to Output");
        }

        private void TxtInput_TextChanged(object sender, EventArgs e)
        {
            if (_suppressAutoSwitch) return;

            _suppressRadioEvent = true;
            rbSourceInput.Checked = true;
            rbSourceOutput.Checked = false;
            _suppressRadioEvent = false;

            _lastOperation = OperationType.None;
            UpdateSourceHighlight();
            UpdateButtonStates();
        }

        private void TxtOutput_TextChanged(object sender, EventArgs e)
        {
            if (_suppressAutoSwitch) return;
            UpdateButtonStates();
        }

        #region Programming Case Button Handlers

        private void btnCamelCase_Click(object sender, EventArgs e)
        {
            ApplyTransformation(ToCamelCase, OperationType.ProgrammingCase, "camelCase");
        }

        private void btnPascalCase_Click(object sender, EventArgs e)
        {
            ApplyTransformation(ToPascalCase, OperationType.ProgrammingCase, "PascalCase");
        }

        private void btnSnakeCase_Click(object sender, EventArgs e)
        {
            ApplyTransformation(ToSnakeCase, OperationType.ProgrammingCase, "snake_case");
        }

        private void btnKebabCase_Click(object sender, EventArgs e)
        {
            ApplyTransformation(ToKebabCase, OperationType.ProgrammingCase, "kebab-case");
        }

        private void btnFlatCase_Click(object sender, EventArgs e)
        {
            ApplyTransformation(ToFlatCase, OperationType.ProgrammingCase, "flatcase");
        }

        private void btnConstantCase_Click(object sender, EventArgs e)
        {
            ApplyTransformation(ToConstantCase, OperationType.ProgrammingCase, "CONSTANT_CASE");
        }

        private void btnDotCase_Click(object sender, EventArgs e)
        {
            ApplyTransformation(ToDotCase, OperationType.ProgrammingCase, "dot.case");
        }

        #endregion

        #region Text Formatting Button Handlers

        private void btnUpperCase_Click(object sender, EventArgs e)
        {
            ApplyTransformation(s => s.ToUpper(), OperationType.TextFormatting, "UPPER CASE");
        }

        private void btnLowerCase_Click(object sender, EventArgs e)
        {
            ApplyTransformation(s => s.ToLower(), OperationType.TextFormatting, "lower case");
        }

        private void btnTitleCase_Click(object sender, EventArgs e)
        {
            ApplyTransformation(ToTitleCase, OperationType.TextFormatting, "Title Case");
        }

        private void btnSentenceCase_Click(object sender, EventArgs e)
        {
            ApplyTransformation(ToSentenceCase, OperationType.TextFormatting, "Sentence case");
        }

        private void btnAlternateCase_Click(object sender, EventArgs e)
        {
            ApplyTransformation(ToAlternateCase, OperationType.TextFormatting, "aLtErNaTe CaSe");
        }

        private void btnInverseCase_Click(object sender, EventArgs e)
        {
            ApplyTransformation(ToInverseCase, OperationType.TextFormatting, "iNVERSE cASE");
        }

        #endregion

        #region Cleanup Button Handlers

        private void btnRemovePunctuation_Click(object sender, EventArgs e)
        {
            ApplyTransformation(RemovePunctuation, OperationType.Cleanup, "Removed punctuation");
        }

        private void btnRemoveSpecial_Click(object sender, EventArgs e)
        {
            ApplyTransformation(RemoveSpecialCharacters, OperationType.Cleanup, "Removed special characters");
        }

        private void btnRemoveLineBreaks_Click(object sender, EventArgs e)
        {
            ApplyTransformation(RemoveLineBreaks, OperationType.Cleanup, "Removed line breaks");
        }

        private void btnRemoveSpaces_Click(object sender, EventArgs e)
        {
            ApplyTransformation(RemoveSpaces, OperationType.Cleanup, "Removed spaces");
        }

        private void btnDeleteDigits_Click(object sender, EventArgs e)
        {
            ApplyTransformation(DeleteDigits, OperationType.Cleanup, "Removed digits");
        }

        private void btnDeleteText_Click(object sender, EventArgs e)
        {
            ApplyTransformation(DeleteText, OperationType.Cleanup, "Removed text (kept digits)");
        }

        #endregion

        #region Action Button Handlers

        private void btnUndo_Click(object sender, EventArgs e)
        {
            if (_undoStack.Count == 0) return;

            _redoStack.Push(txtOutput.Text);

            _suppressAutoSwitch = true;
            txtOutput.Text = _undoStack.Pop();
            _suppressAutoSwitch = false;

            UpdateButtonStates();
            UpdateUndoRedoButtons();
            UpdateStatus("Undo performed (" + _undoStack.Count + " remaining)");
        }

        private void btnRedo_Click(object sender, EventArgs e)
        {
            if (_redoStack.Count == 0) return;

            _undoStack.Push(txtOutput.Text);

            _suppressAutoSwitch = true;
            txtOutput.Text = _redoStack.Pop();
            _suppressAutoSwitch = false;

            UpdateButtonStates();
            UpdateUndoRedoButtons();
            UpdateStatus("Redo performed (" + _redoStack.Count + " remaining)");
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOutput.Text)) return;

            Clipboard.SetText(txtOutput.Text);
            UpdateStatus("\u2713 Copied to clipboard!");
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            _suppressAutoSwitch = true;
            _suppressRadioEvent = true;

            var temp = txtInput.Text;
            txtInput.Text = txtOutput.Text;
            txtOutput.Text = temp;

            rbSourceInput.Checked = true;
            rbSourceOutput.Checked = false;

            _suppressRadioEvent = false;
            _suppressAutoSwitch = false;

            _lastOperation = OperationType.None;
            UpdateSourceHighlight();
            UpdateButtonStates();
            UpdateStatus("Swapped input and output");
        }

        private void btnTopMost_Click(object sender, EventArgs e)
        {
            TopMost = !TopMost;

            btnTopMost.BackColor = TopMost
                ? Color.FromArgb(220, 53, 69)
                : Color.FromArgb(108, 117, 125);
            btnTopMost.Text = TopMost ? "Top: ON" : "Top: OFF";

            UpdateStatus(TopMost ? "Window pinned on top" : "Window unpinned");
        }

        private void btnAutoSwitch_Click(object sender, EventArgs e)
        {
            _autoSwitchEnabled = !_autoSwitchEnabled;
            UpdateAutoSwitchButton();
            SaveSettings();
            UpdateStatus(_autoSwitchEnabled
                ? "Auto-Switch ON: Source will switch to Output after each conversion"
                : "Auto-Switch OFF: Source will stay on current selection");
        }

        #endregion

        #region Panel Action Button Handlers

        private void btnInputClear_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtInput.Text)) return;

            _suppressAutoSwitch = true;
            txtInput.Text = string.Empty;
            _suppressAutoSwitch = false;

            _lastOperation = OperationType.None;
            UpdateButtonStates();
            UpdateStatus("Input cleared");
        }

        private void btnInputPaste_Click(object sender, EventArgs e)
        {
            if (!Clipboard.ContainsText()) return;

            _suppressAutoSwitch = true;

            if (txtInput.SelectionLength > 0)
            {
                var selStart = txtInput.SelectionStart;
                var clipText = Clipboard.GetText();
                txtInput.Text = txtInput.Text.Remove(selStart, txtInput.SelectionLength)
                                             .Insert(selStart, clipText);
                txtInput.SelectionStart = selStart + clipText.Length;
            }
            else
            {
                txtInput.Text = Clipboard.GetText();
            }

            _suppressAutoSwitch = false;

            _suppressRadioEvent = true;
            rbSourceInput.Checked = true;
            rbSourceOutput.Checked = false;
            _suppressRadioEvent = false;

            _lastOperation = OperationType.None;
            UpdateSourceHighlight();
            UpdateButtonStates();
            UpdateStatus("Pasted from clipboard");
        }

        private void btnOutputClear_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOutput.Text)) return;

            SaveToUndoStack();

            _suppressAutoSwitch = true;
            txtOutput.Text = string.Empty;
            _suppressAutoSwitch = false;

            UpdateButtonStates();
            UpdateUndoRedoButtons();
            UpdateStatus("Output cleared");
        }

        private void btnOutputCopy_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOutput.Text)) return;

            Clipboard.SetText(txtOutput.Text);
            UpdateStatus("\u2713 Copied to clipboard!");
        }

        #endregion

        #region Transformation Methods

        private void ApplyTransformation(Func<string, string> transformation, OperationType operationType, string operationName)
        {
            string sourceText = GetSourceText();
            if (string.IsNullOrEmpty(sourceText)) return;

            SaveToUndoStack();

            string result = transformation(sourceText);

            _suppressAutoSwitch = true;
            _suppressRadioEvent = true;

            txtOutput.Text = result;

            if (_autoSwitchEnabled)
            {
                rbSourceInput.Checked = false;
                rbSourceOutput.Checked = true;
            }

            _suppressRadioEvent = false;
            _suppressAutoSwitch = false;

            _lastOperation = operationType;

            UpdateSourceHighlight();
            UpdateButtonStates();
            UpdateUndoRedoButtons();

            if (_autoSwitchEnabled)
            {
                UpdateStatus("Applied " + operationName + " - Source switched to Output");
            }
            else
            {
                UpdateStatus("Applied " + operationName);
            }
        }

        private string NormalizeText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            var result = Regex.Replace(text, @"[^a-zA-Z0-9\s]", " ");
            result = Regex.Replace(result, @"\s+", " ");
            return result.Trim();
        }

        private string[] GetWords(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return Array.Empty<string>();

            var normalized = NormalizeText(text);
            return normalized.ToLower()
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        }

        private string Capitalize(string word)
        {
            if (string.IsNullOrEmpty(word)) return word;
            return char.ToUpper(word[0]) + word.Substring(1);
        }

        private string ToCamelCase(string text)
        {
            var words = GetWords(text);
            if (words.Length == 0) return string.Empty;
            return words[0] + string.Concat(words.Skip(1).Select(Capitalize));
        }

        private string ToPascalCase(string text)
        {
            return string.Concat(GetWords(text).Select(Capitalize));
        }

        private string ToSnakeCase(string text)
        {
            return string.Join("_", GetWords(text));
        }

        private string ToKebabCase(string text)
        {
            return string.Join("-", GetWords(text));
        }

        private string ToFlatCase(string text)
        {
            return string.Concat(GetWords(text));
        }

        private string ToConstantCase(string text)
        {
            return string.Join("_", GetWords(text)).ToUpper();
        }

        private string ToDotCase(string text)
        {
            return string.Join(".", GetWords(text));
        }

        private string ToTitleCase(string text)
        {
            return Regex.Replace(text.ToLower(), @"\b\w", m => m.Value.ToUpper());
        }

        private string ToSentenceCase(string text)
        {
            return Regex.Replace(text.ToLower(), @"(^\s*\w|[.!?]\s*\w)", m => m.Value.ToUpper());
        }

        private string ToAlternateCase(string text)
        {
            var result = new StringBuilder(text.Length);
            var toggle = false;

            foreach (var c in text)
            {
                if (char.IsLetter(c))
                {
                    result.Append(toggle ? char.ToUpper(c) : char.ToLower(c));
                    toggle = !toggle;
                }
                else
                {
                    result.Append(c);
                }
            }
            return result.ToString();
        }

        private string ToInverseCase(string text)
        {
            var result = new StringBuilder(text.Length);

            foreach (var c in text)
            {
                if (char.IsUpper(c))
                    result.Append(char.ToLower(c));
                else if (char.IsLower(c))
                    result.Append(char.ToUpper(c));
                else
                    result.Append(c);
            }
            return result.ToString();
        }

        private string RemovePunctuation(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;

            var result = Regex.Replace(text, @"\p{P}", " ");
            result = Regex.Replace(result, @" +", " ");
            return result.Trim();
        }

        private string RemoveSpecialCharacters(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;

            var result = Regex.Replace(text, @"[^a-zA-Z0-9\s]", " ");
            result = Regex.Replace(result, @"[ \t]+", " ");
            result = Regex.Replace(result, @" *(\r?\n) *", "$1");
            return result.Trim();
        }

        private string RemoveLineBreaks(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;

            var result = Regex.Replace(text, @"[\r\n]+", " ");
            result = Regex.Replace(result, @" +", " ");
            return result.Trim();
        }

        private string RemoveSpaces(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            return Regex.Replace(text, @"[ \t]+", "");
        }

        private string DeleteDigits(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            return Regex.Replace(text, @"\d", "");
        }

        private string DeleteText(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            return Regex.Replace(text, @"[^\d\s\r\n]", "");
        }

        #endregion

        #region Helper Methods

        private string GetSourceText()
        {
            return rbSourceInput.Checked ? txtInput.Text : txtOutput.Text;
        }

        private void SaveToUndoStack()
        {
            var currentOutput = txtOutput.Text;
            if (_undoStack.Count == 0 || _undoStack.Peek() != currentOutput)
            {
                _undoStack.Push(currentOutput);
            }
            _redoStack.Clear();
        }

        #endregion

        #region UI Update Methods

        private void UpdateSourceHighlight()
        {
            bool isInputSource = rbSourceInput.Checked;
            var theme = ThemeManager.CurrentTheme;

            if (isInputSource)
            {
                txtInput.BackColor = theme.InputBackgroundActive;
                txtOutput.BackColor = theme.OutputBackground;
                rbSourceInput.Text = "\u25CF Use as Source";
                rbSourceInput.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                rbSourceOutput.Text = "\u25CB Use as Source";
                rbSourceOutput.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
                lblSourceIndicator.Text = "Source: Input";
                lblSourceIndicator.ForeColor = theme.RadioInputForeground;
            }
            else
            {
                txtInput.BackColor = theme.InputBackground;
                txtOutput.BackColor = theme.OutputBackgroundActive;
                rbSourceInput.Text = "\u25CB Use as Source";
                rbSourceInput.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
                rbSourceOutput.Text = "\u25CF Use as Source";
                rbSourceOutput.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                lblSourceIndicator.Text = "Source: Output";
                lblSourceIndicator.ForeColor = theme.RadioOutputForeground;
            }
        }

        private void UpdateButtonStates()
        {
            var sourceText = GetSourceText();
            var hasText = !string.IsNullOrEmpty(sourceText);
            var hasLineBreaks = hasText && (sourceText.Contains("\r") || sourceText.Contains("\n"));
            var hasPunctuation = hasText && Regex.IsMatch(sourceText, @"\p{P}");
            var hasSpecialChars = hasText && Regex.IsMatch(sourceText, @"[^a-zA-Z0-9\s\r\n]");
            var hasSpaces = hasText && Regex.IsMatch(sourceText, @"[ \t]");
            var hasDigits = hasText && Regex.IsMatch(sourceText, @"\d");
            var hasLetters = hasText && Regex.IsMatch(sourceText, @"[a-zA-Z]");

            SetButtonsEnabled(hasText, btnCamelCase, btnPascalCase, btnSnakeCase,
                btnKebabCase, btnFlatCase, btnConstantCase, btnDotCase);

            SetButtonsEnabled(hasText, btnUpperCase, btnLowerCase, btnAlternateCase, btnInverseCase);

            var canApplyTitleSentence = hasText && (hasSpaces || hasLineBreaks || _lastOperation != OperationType.ProgrammingCase);
            SetButtonsEnabled(canApplyTitleSentence, btnTitleCase, btnSentenceCase);

            btnRemovePunctuation.Enabled = hasPunctuation;
            btnRemoveSpecial.Enabled = hasSpecialChars;
            btnRemoveLineBreaks.Enabled = hasLineBreaks;
            btnRemoveSpaces.Enabled = hasSpaces;
            btnDeleteDigits.Enabled = hasDigits;
            btnDeleteText.Enabled = hasLetters;

            btnCopy.Enabled = !string.IsNullOrEmpty(txtOutput.Text);
            btnSwap.Enabled = !string.IsNullOrEmpty(txtInput.Text) || !string.IsNullOrEmpty(txtOutput.Text);

            // Panel action buttons
            btnInputClear.Enabled = !string.IsNullOrEmpty(txtInput.Text);
            btnInputPaste.Enabled = Clipboard.ContainsText();
            btnOutputClear.Enabled = !string.IsNullOrEmpty(txtOutput.Text);
            btnOutputCopy.Enabled = !string.IsNullOrEmpty(txtOutput.Text);
        }

        private void SetButtonsEnabled(bool enabled, params Button[] buttons)
        {
            foreach (var btn in buttons)
            {
                btn.Enabled = enabled;
            }
        }

        private void UpdateUndoRedoButtons()
        {
            int undoCount = _undoStack.Count;
            int redoCount = _redoStack.Count;

            btnUndo.Enabled = undoCount > 0;
            btnUndo.Text = undoCount > 0 ? "\u21B6 Undo (" + undoCount + ")" : "\u21B6 Undo";

            btnRedo.Enabled = redoCount > 0;
            btnRedo.Text = redoCount > 0 ? "\u21B7 Redo (" + redoCount + ")" : "\u21B7 Redo";
        }

        private void UpdateAutoSwitchButton()
        {
            btnAutoSwitch.EnabledChanged -= Button_EnabledChanged;

            if (_autoSwitchEnabled)
            {
                btnAutoSwitch.BackColor = Color.FromArgb(40, 167, 69);
                btnAutoSwitch.Text = "\u2713 Auto-Switch";
            }
            else
            {
                btnAutoSwitch.BackColor = Color.FromArgb(108, 117, 125);
                btnAutoSwitch.Text = "\u2717 Auto-Switch";
            }

            btnAutoSwitch.Invalidate();
            btnAutoSwitch.Update();
        }

        private void UpdateStatus(string message)
        {
            lblStatus.Text = message;
        }

        #endregion
    }
}
