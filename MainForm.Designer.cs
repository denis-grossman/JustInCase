namespace JustInCase
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblSourceIndicator = new System.Windows.Forms.ToolStripStatusLabel();
            this.panelActions = new System.Windows.Forms.Panel();
            this.btnTopMost = new System.Windows.Forms.Button();
            this.btnTheme = new System.Windows.Forms.Button();
            this.btnAutoSwitch = new System.Windows.Forms.Button();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnRedo = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.lblActions = new System.Windows.Forms.Label();
            this.panelCleanup = new System.Windows.Forms.Panel();
            this.lblCleanup = new System.Windows.Forms.Label();
            this.btnRemovePunctuation = new System.Windows.Forms.Button();
            this.btnRemoveSpecial = new System.Windows.Forms.Button();
            this.btnRemoveLineBreaks = new System.Windows.Forms.Button();
            this.btnRemoveSpaces = new System.Windows.Forms.Button();
            this.btnDeleteDigits = new System.Windows.Forms.Button();
            this.btnDeleteText = new System.Windows.Forms.Button();
            this.panelTextFormat = new System.Windows.Forms.Panel();
            this.lblTextFormat = new System.Windows.Forms.Label();
            this.btnUpperCase = new System.Windows.Forms.Button();
            this.btnLowerCase = new System.Windows.Forms.Button();
            this.btnTitleCase = new System.Windows.Forms.Button();
            this.btnSentenceCase = new System.Windows.Forms.Button();
            this.btnAlternateCase = new System.Windows.Forms.Button();
            this.btnInverseCase = new System.Windows.Forms.Button();
            this.panelProgramming = new System.Windows.Forms.Panel();
            this.lblProgramming = new System.Windows.Forms.Label();
            this.btnCamelCase = new System.Windows.Forms.Button();
            this.btnPascalCase = new System.Windows.Forms.Button();
            this.btnSnakeCase = new System.Windows.Forms.Button();
            this.btnKebabCase = new System.Windows.Forms.Button();
            this.btnFlatCase = new System.Windows.Forms.Button();
            this.btnConstantCase = new System.Windows.Forms.Button();
            this.btnDotCase = new System.Windows.Forms.Button();
            this.panelTextAreas = new System.Windows.Forms.Panel();
            this.tableTextAreas = new System.Windows.Forms.TableLayoutPanel();
            this.panelInput = new System.Windows.Forms.Panel();
            this.txtInput = new System.Windows.Forms.TextBox();
            this.rbSourceInput = new System.Windows.Forms.RadioButton();
            this.panelInputHeader = new System.Windows.Forms.Panel();
            this.lblInput = new System.Windows.Forms.Label();
            this.btnInputClear = new System.Windows.Forms.Button();
            this.btnInputPaste = new System.Windows.Forms.Button();
            this.panelMiddle = new System.Windows.Forms.Panel();
            this.btnSwap = new System.Windows.Forms.Button();
            this.panelOutput = new System.Windows.Forms.Panel();
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.rbSourceOutput = new System.Windows.Forms.RadioButton();
            this.panelOutputHeader = new System.Windows.Forms.Panel();
            this.lblOutput = new System.Windows.Forms.Label();
            this.btnOutputClear = new System.Windows.Forms.Button();
            this.btnOutputCopy = new System.Windows.Forms.Button();
            this.statusStrip.SuspendLayout();
            this.panelActions.SuspendLayout();
            this.panelCleanup.SuspendLayout();
            this.panelTextFormat.SuspendLayout();
            this.panelProgramming.SuspendLayout();
            this.panelTextAreas.SuspendLayout();
            this.tableTextAreas.SuspendLayout();
            this.panelInput.SuspendLayout();
            this.panelInputHeader.SuspendLayout();
            this.panelMiddle.SuspendLayout();
            this.panelOutput.SuspendLayout();
            this.panelOutputHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.lblSourceIndicator});
            this.statusStrip.Location = new System.Drawing.Point(10, 529);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1064, 22);
            this.statusStrip.TabIndex = 5;
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(972, 17);
            this.lblStatus.Spring = true;
            this.lblStatus.Text = "Ready - Enter text and click a conversion button";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSourceIndicator
            // 
            this.lblSourceIndicator.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblSourceIndicator.Name = "lblSourceIndicator";
            this.lblSourceIndicator.Size = new System.Drawing.Size(77, 17);
            this.lblSourceIndicator.Text = "Source: Input";
            // 
            // panelActions
            // 
            this.panelActions.Controls.Add(this.btnTopMost);
            this.panelActions.Controls.Add(this.btnTheme);
            this.panelActions.Controls.Add(this.btnAutoSwitch);
            this.panelActions.Controls.Add(this.btnCopy);
            this.panelActions.Controls.Add(this.btnRedo);
            this.panelActions.Controls.Add(this.btnUndo);
            this.panelActions.Controls.Add(this.lblActions);
            this.panelActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelActions.Location = new System.Drawing.Point(10, 479);
            this.panelActions.Name = "panelActions";
            this.panelActions.Padding = new System.Windows.Forms.Padding(5);
            this.panelActions.Size = new System.Drawing.Size(1064, 50);
            this.panelActions.TabIndex = 4;
            // 
            // btnUndo
            // 
            this.btnUndo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(66)))), ((int)(((byte)(193)))));
            this.btnUndo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUndo.FlatAppearance.BorderSize = 0;
            this.btnUndo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUndo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnUndo.ForeColor = System.Drawing.Color.White;
            this.btnUndo.Location = new System.Drawing.Point(70, 10);
            this.btnUndo.Name = "btnUndo";
            this.btnUndo.Size = new System.Drawing.Size(80, 28);
            this.btnUndo.TabIndex = 0;
            this.btnUndo.Text = "↶ Undo";
            this.btnUndo.UseVisualStyleBackColor = false;
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            // 
            // btnRedo
            // 
            this.btnRedo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(66)))), ((int)(((byte)(193)))));
            this.btnRedo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRedo.FlatAppearance.BorderSize = 0;
            this.btnRedo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRedo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnRedo.ForeColor = System.Drawing.Color.White;
            this.btnRedo.Location = new System.Drawing.Point(155, 10);
            this.btnRedo.Name = "btnRedo";
            this.btnRedo.Size = new System.Drawing.Size(80, 28);
            this.btnRedo.TabIndex = 1;
            this.btnRedo.Text = "↷ Redo";
            this.btnRedo.UseVisualStyleBackColor = false;
            this.btnRedo.Click += new System.EventHandler(this.btnRedo_Click);
            // 
            // btnCopy
            // 
            this.btnCopy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnCopy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCopy.FlatAppearance.BorderSize = 0;
            this.btnCopy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopy.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnCopy.ForeColor = System.Drawing.Color.White;
            this.btnCopy.Location = new System.Drawing.Point(240, 10);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(75, 28);
            this.btnCopy.TabIndex = 2;
            this.btnCopy.Text = "Copy";
            this.btnCopy.UseVisualStyleBackColor = false;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // btnAutoSwitch
            // 
            this.btnAutoSwitch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnAutoSwitch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAutoSwitch.FlatAppearance.BorderSize = 0;
            this.btnAutoSwitch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAutoSwitch.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnAutoSwitch.ForeColor = System.Drawing.Color.White;
            this.btnAutoSwitch.Location = new System.Drawing.Point(320, 10);
            this.btnAutoSwitch.Name = "btnAutoSwitch";
            this.btnAutoSwitch.Size = new System.Drawing.Size(100, 28);
            this.btnAutoSwitch.TabIndex = 3;
            this.btnAutoSwitch.Text = "✓ Auto-Switch";
            this.btnAutoSwitch.UseVisualStyleBackColor = false;
            this.btnAutoSwitch.Click += new System.EventHandler(this.btnAutoSwitch_Click);
            // 
            // btnTheme
            // 
            this.btnTheme.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(58)))), ((int)(((byte)(64)))));
            this.btnTheme.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTheme.FlatAppearance.BorderSize = 0;
            this.btnTheme.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTheme.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnTheme.ForeColor = System.Drawing.Color.White;
            this.btnTheme.Location = new System.Drawing.Point(425, 10);
            this.btnTheme.Name = "btnTheme";
            this.btnTheme.Size = new System.Drawing.Size(90, 28);
            this.btnTheme.TabIndex = 4;
            this.btnTheme.Text = "🌙 Dark";
            this.btnTheme.UseVisualStyleBackColor = false;
            this.btnTheme.Click += new System.EventHandler(this.btnTheme_Click);
            // 
            // btnTopMost
            // 
            this.btnTopMost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnTopMost.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTopMost.FlatAppearance.BorderSize = 0;
            this.btnTopMost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTopMost.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnTopMost.ForeColor = System.Drawing.Color.White;
            this.btnTopMost.Location = new System.Drawing.Point(520, 10);
            this.btnTopMost.Name = "btnTopMost";
            this.btnTopMost.Size = new System.Drawing.Size(90, 28);
            this.btnTopMost.TabIndex = 5;
            this.btnTopMost.Text = "Top: OFF";
            this.btnTopMost.UseVisualStyleBackColor = false;
            this.btnTopMost.Click += new System.EventHandler(this.btnTopMost_Click);
            // 
            // lblActions
            // 
            this.lblActions.AutoSize = true;
            this.lblActions.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblActions.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblActions.Location = new System.Drawing.Point(8, 16);
            this.lblActions.Name = "lblActions";
            this.lblActions.Size = new System.Drawing.Size(51, 15);
            this.lblActions.TabIndex = 6;
            this.lblActions.Text = "Actions:";
            // 
            // panelCleanup
            // 
            this.panelCleanup.Controls.Add(this.lblCleanup);
            this.panelCleanup.Controls.Add(this.btnRemovePunctuation);
            this.panelCleanup.Controls.Add(this.btnRemoveSpecial);
            this.panelCleanup.Controls.Add(this.btnRemoveLineBreaks);
            this.panelCleanup.Controls.Add(this.btnRemoveSpaces);
            this.panelCleanup.Controls.Add(this.btnDeleteDigits);
            this.panelCleanup.Controls.Add(this.btnDeleteText);
            this.panelCleanup.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelCleanup.Location = new System.Drawing.Point(10, 429);
            this.panelCleanup.Name = "panelCleanup";
            this.panelCleanup.Padding = new System.Windows.Forms.Padding(5);
            this.panelCleanup.Size = new System.Drawing.Size(1064, 50);
            this.panelCleanup.TabIndex = 3;
            // 
            // lblCleanup
            // 
            this.lblCleanup.AutoSize = true;
            this.lblCleanup.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCleanup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.lblCleanup.Location = new System.Drawing.Point(8, 16);
            this.lblCleanup.Name = "lblCleanup";
            this.lblCleanup.Size = new System.Drawing.Size(54, 15);
            this.lblCleanup.TabIndex = 0;
            this.lblCleanup.Text = "Cleanup:";
            // 
            // btnRemovePunctuation
            // 
            this.btnRemovePunctuation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(153)))), ((int)(((byte)(0)))));
            this.btnRemovePunctuation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemovePunctuation.FlatAppearance.BorderSize = 0;
            this.btnRemovePunctuation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemovePunctuation.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnRemovePunctuation.ForeColor = System.Drawing.Color.White;
            this.btnRemovePunctuation.Location = new System.Drawing.Point(80, 10);
            this.btnRemovePunctuation.Name = "btnRemovePunctuation";
            this.btnRemovePunctuation.Size = new System.Drawing.Size(100, 28);
            this.btnRemovePunctuation.TabIndex = 1;
            this.btnRemovePunctuation.Text = "Punctuation";
            this.btnRemovePunctuation.UseVisualStyleBackColor = false;
            this.btnRemovePunctuation.Click += new System.EventHandler(this.btnRemovePunctuation_Click);
            // 
            // btnRemoveSpecial
            // 
            this.btnRemoveSpecial.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(153)))), ((int)(((byte)(0)))));
            this.btnRemoveSpecial.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveSpecial.FlatAppearance.BorderSize = 0;
            this.btnRemoveSpecial.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveSpecial.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnRemoveSpecial.ForeColor = System.Drawing.Color.White;
            this.btnRemoveSpecial.Location = new System.Drawing.Point(188, 10);
            this.btnRemoveSpecial.Name = "btnRemoveSpecial";
            this.btnRemoveSpecial.Size = new System.Drawing.Size(105, 28);
            this.btnRemoveSpecial.TabIndex = 2;
            this.btnRemoveSpecial.Text = "Special Chars";
            this.btnRemoveSpecial.UseVisualStyleBackColor = false;
            this.btnRemoveSpecial.Click += new System.EventHandler(this.btnRemoveSpecial_Click);
            // 
            // btnRemoveLineBreaks
            // 
            this.btnRemoveLineBreaks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(153)))), ((int)(((byte)(0)))));
            this.btnRemoveLineBreaks.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveLineBreaks.FlatAppearance.BorderSize = 0;
            this.btnRemoveLineBreaks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveLineBreaks.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnRemoveLineBreaks.ForeColor = System.Drawing.Color.White;
            this.btnRemoveLineBreaks.Location = new System.Drawing.Point(301, 10);
            this.btnRemoveLineBreaks.Name = "btnRemoveLineBreaks";
            this.btnRemoveLineBreaks.Size = new System.Drawing.Size(100, 28);
            this.btnRemoveLineBreaks.TabIndex = 3;
            this.btnRemoveLineBreaks.Text = "Line Breaks";
            this.btnRemoveLineBreaks.UseVisualStyleBackColor = false;
            this.btnRemoveLineBreaks.Click += new System.EventHandler(this.btnRemoveLineBreaks_Click);
            // 
            // btnRemoveSpaces
            // 
            this.btnRemoveSpaces.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(153)))), ((int)(((byte)(0)))));
            this.btnRemoveSpaces.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveSpaces.FlatAppearance.BorderSize = 0;
            this.btnRemoveSpaces.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveSpaces.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnRemoveSpaces.ForeColor = System.Drawing.Color.White;
            this.btnRemoveSpaces.Location = new System.Drawing.Point(409, 10);
            this.btnRemoveSpaces.Name = "btnRemoveSpaces";
            this.btnRemoveSpaces.Size = new System.Drawing.Size(70, 28);
            this.btnRemoveSpaces.TabIndex = 4;
            this.btnRemoveSpaces.Text = "Spaces";
            this.btnRemoveSpaces.UseVisualStyleBackColor = false;
            this.btnRemoveSpaces.Click += new System.EventHandler(this.btnRemoveSpaces_Click);
            // 
            // btnDeleteDigits
            // 
            this.btnDeleteDigits.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(153)))), ((int)(((byte)(0)))));
            this.btnDeleteDigits.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteDigits.FlatAppearance.BorderSize = 0;
            this.btnDeleteDigits.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteDigits.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnDeleteDigits.ForeColor = System.Drawing.Color.White;
            this.btnDeleteDigits.Location = new System.Drawing.Point(487, 10);
            this.btnDeleteDigits.Name = "btnDeleteDigits";
            this.btnDeleteDigits.Size = new System.Drawing.Size(70, 28);
            this.btnDeleteDigits.TabIndex = 5;
            this.btnDeleteDigits.Text = "Digits";
            this.btnDeleteDigits.UseVisualStyleBackColor = false;
            this.btnDeleteDigits.Click += new System.EventHandler(this.btnDeleteDigits_Click);
            // 
            // btnDeleteText
            // 
            this.btnDeleteText.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(153)))), ((int)(((byte)(0)))));
            this.btnDeleteText.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteText.FlatAppearance.BorderSize = 0;
            this.btnDeleteText.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteText.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnDeleteText.ForeColor = System.Drawing.Color.White;
            this.btnDeleteText.Location = new System.Drawing.Point(565, 10);
            this.btnDeleteText.Name = "btnDeleteText";
            this.btnDeleteText.Size = new System.Drawing.Size(70, 28);
            this.btnDeleteText.TabIndex = 6;
            this.btnDeleteText.Text = "Text";
            this.btnDeleteText.UseVisualStyleBackColor = false;
            this.btnDeleteText.Click += new System.EventHandler(this.btnDeleteText_Click);
            // 
            // panelTextFormat
            // 
            this.panelTextFormat.Controls.Add(this.lblTextFormat);
            this.panelTextFormat.Controls.Add(this.btnUpperCase);
            this.panelTextFormat.Controls.Add(this.btnLowerCase);
            this.panelTextFormat.Controls.Add(this.btnTitleCase);
            this.panelTextFormat.Controls.Add(this.btnSentenceCase);
            this.panelTextFormat.Controls.Add(this.btnAlternateCase);
            this.panelTextFormat.Controls.Add(this.btnInverseCase);
            this.panelTextFormat.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelTextFormat.Location = new System.Drawing.Point(10, 379);
            this.panelTextFormat.Name = "panelTextFormat";
            this.panelTextFormat.Padding = new System.Windows.Forms.Padding(5);
            this.panelTextFormat.Size = new System.Drawing.Size(1064, 50);
            this.panelTextFormat.TabIndex = 2;
            // 
            // lblTextFormat
            // 
            this.lblTextFormat.AutoSize = true;
            this.lblTextFormat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTextFormat.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTextFormat.Location = new System.Drawing.Point(8, 16);
            this.lblTextFormat.Name = "lblTextFormat";
            this.lblTextFormat.Size = new System.Drawing.Size(72, 15);
            this.lblTextFormat.TabIndex = 0;
            this.lblTextFormat.Text = "Formatting:";
            // 
            // btnUpperCase
            // 
            this.btnUpperCase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnUpperCase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpperCase.FlatAppearance.BorderSize = 0;
            this.btnUpperCase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpperCase.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnUpperCase.ForeColor = System.Drawing.Color.White;
            this.btnUpperCase.Location = new System.Drawing.Point(80, 10);
            this.btnUpperCase.Name = "btnUpperCase";
            this.btnUpperCase.Size = new System.Drawing.Size(70, 28);
            this.btnUpperCase.TabIndex = 1;
            this.btnUpperCase.Text = "UPPER";
            this.btnUpperCase.UseVisualStyleBackColor = false;
            this.btnUpperCase.Click += new System.EventHandler(this.btnUpperCase_Click);
            // 
            // btnLowerCase
            // 
            this.btnLowerCase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnLowerCase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLowerCase.FlatAppearance.BorderSize = 0;
            this.btnLowerCase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLowerCase.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnLowerCase.ForeColor = System.Drawing.Color.White;
            this.btnLowerCase.Location = new System.Drawing.Point(158, 10);
            this.btnLowerCase.Name = "btnLowerCase";
            this.btnLowerCase.Size = new System.Drawing.Size(70, 28);
            this.btnLowerCase.TabIndex = 2;
            this.btnLowerCase.Text = "lower";
            this.btnLowerCase.UseVisualStyleBackColor = false;
            this.btnLowerCase.Click += new System.EventHandler(this.btnLowerCase_Click);
            // 
            // btnTitleCase
            // 
            this.btnTitleCase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnTitleCase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTitleCase.FlatAppearance.BorderSize = 0;
            this.btnTitleCase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTitleCase.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnTitleCase.ForeColor = System.Drawing.Color.White;
            this.btnTitleCase.Location = new System.Drawing.Point(236, 10);
            this.btnTitleCase.Name = "btnTitleCase";
            this.btnTitleCase.Size = new System.Drawing.Size(90, 28);
            this.btnTitleCase.TabIndex = 3;
            this.btnTitleCase.Text = "Title Case";
            this.btnTitleCase.UseVisualStyleBackColor = false;
            this.btnTitleCase.Click += new System.EventHandler(this.btnTitleCase_Click);
            // 
            // btnSentenceCase
            // 
            this.btnSentenceCase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnSentenceCase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSentenceCase.FlatAppearance.BorderSize = 0;
            this.btnSentenceCase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSentenceCase.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnSentenceCase.ForeColor = System.Drawing.Color.White;
            this.btnSentenceCase.Location = new System.Drawing.Point(334, 10);
            this.btnSentenceCase.Name = "btnSentenceCase";
            this.btnSentenceCase.Size = new System.Drawing.Size(85, 28);
            this.btnSentenceCase.TabIndex = 4;
            this.btnSentenceCase.Text = "Sentence";
            this.btnSentenceCase.UseVisualStyleBackColor = false;
            this.btnSentenceCase.Click += new System.EventHandler(this.btnSentenceCase_Click);
            // 
            // btnAlternateCase
            // 
            this.btnAlternateCase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnAlternateCase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAlternateCase.FlatAppearance.BorderSize = 0;
            this.btnAlternateCase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlternateCase.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnAlternateCase.ForeColor = System.Drawing.Color.White;
            this.btnAlternateCase.Location = new System.Drawing.Point(427, 10);
            this.btnAlternateCase.Name = "btnAlternateCase";
            this.btnAlternateCase.Size = new System.Drawing.Size(90, 28);
            this.btnAlternateCase.TabIndex = 5;
            this.btnAlternateCase.Text = "aLtErNaTe";
            this.btnAlternateCase.UseVisualStyleBackColor = false;
            this.btnAlternateCase.Click += new System.EventHandler(this.btnAlternateCase_Click);
            // 
            // btnInverseCase
            // 
            this.btnInverseCase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnInverseCase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInverseCase.FlatAppearance.BorderSize = 0;
            this.btnInverseCase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInverseCase.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnInverseCase.ForeColor = System.Drawing.Color.White;
            this.btnInverseCase.Location = new System.Drawing.Point(525, 10);
            this.btnInverseCase.Name = "btnInverseCase";
            this.btnInverseCase.Size = new System.Drawing.Size(85, 28);
            this.btnInverseCase.TabIndex = 6;
            this.btnInverseCase.Text = "iNVERSE";
            this.btnInverseCase.UseVisualStyleBackColor = false;
            this.btnInverseCase.Click += new System.EventHandler(this.btnInverseCase_Click);
            // 
            // panelProgramming
            // 
            this.panelProgramming.Controls.Add(this.lblProgramming);
            this.panelProgramming.Controls.Add(this.btnCamelCase);
            this.panelProgramming.Controls.Add(this.btnPascalCase);
            this.panelProgramming.Controls.Add(this.btnSnakeCase);
            this.panelProgramming.Controls.Add(this.btnKebabCase);
            this.panelProgramming.Controls.Add(this.btnFlatCase);
            this.panelProgramming.Controls.Add(this.btnConstantCase);
            this.panelProgramming.Controls.Add(this.btnDotCase);
            this.panelProgramming.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelProgramming.Location = new System.Drawing.Point(10, 329);
            this.panelProgramming.Name = "panelProgramming";
            this.panelProgramming.Padding = new System.Windows.Forms.Padding(5);
            this.panelProgramming.Size = new System.Drawing.Size(1064, 50);
            this.panelProgramming.TabIndex = 1;
            // 
            // lblProgramming
            // 
            this.lblProgramming.AutoSize = true;
            this.lblProgramming.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProgramming.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblProgramming.Location = new System.Drawing.Point(8, 16);
            this.lblProgramming.Name = "lblProgramming";
            this.lblProgramming.Size = new System.Drawing.Size(59, 15);
            this.lblProgramming.TabIndex = 0;
            this.lblProgramming.Text = "Variables:";
            // 
            // btnCamelCase
            // 
            this.btnCamelCase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnCamelCase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCamelCase.FlatAppearance.BorderSize = 0;
            this.btnCamelCase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCamelCase.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnCamelCase.ForeColor = System.Drawing.Color.White;
            this.btnCamelCase.Location = new System.Drawing.Point(80, 10);
            this.btnCamelCase.Name = "btnCamelCase";
            this.btnCamelCase.Size = new System.Drawing.Size(90, 28);
            this.btnCamelCase.TabIndex = 1;
            this.btnCamelCase.Text = "camelCase";
            this.btnCamelCase.UseVisualStyleBackColor = false;
            this.btnCamelCase.Click += new System.EventHandler(this.btnCamelCase_Click);
            // 
            // btnPascalCase
            // 
            this.btnPascalCase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnPascalCase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPascalCase.FlatAppearance.BorderSize = 0;
            this.btnPascalCase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPascalCase.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnPascalCase.ForeColor = System.Drawing.Color.White;
            this.btnPascalCase.Location = new System.Drawing.Point(178, 10);
            this.btnPascalCase.Name = "btnPascalCase";
            this.btnPascalCase.Size = new System.Drawing.Size(95, 28);
            this.btnPascalCase.TabIndex = 2;
            this.btnPascalCase.Text = "PascalCase";
            this.btnPascalCase.UseVisualStyleBackColor = false;
            this.btnPascalCase.Click += new System.EventHandler(this.btnPascalCase_Click);
            // 
            // btnSnakeCase
            // 
            this.btnSnakeCase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnSnakeCase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSnakeCase.FlatAppearance.BorderSize = 0;
            this.btnSnakeCase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSnakeCase.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnSnakeCase.ForeColor = System.Drawing.Color.White;
            this.btnSnakeCase.Location = new System.Drawing.Point(281, 10);
            this.btnSnakeCase.Name = "btnSnakeCase";
            this.btnSnakeCase.Size = new System.Drawing.Size(95, 28);
            this.btnSnakeCase.TabIndex = 3;
            this.btnSnakeCase.Text = "snake_case";
            this.btnSnakeCase.UseVisualStyleBackColor = false;
            this.btnSnakeCase.Click += new System.EventHandler(this.btnSnakeCase_Click);
            // 
            // btnKebabCase
            // 
            this.btnKebabCase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnKebabCase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKebabCase.FlatAppearance.BorderSize = 0;
            this.btnKebabCase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKebabCase.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnKebabCase.ForeColor = System.Drawing.Color.White;
            this.btnKebabCase.Location = new System.Drawing.Point(384, 10);
            this.btnKebabCase.Name = "btnKebabCase";
            this.btnKebabCase.Size = new System.Drawing.Size(95, 28);
            this.btnKebabCase.TabIndex = 4;
            this.btnKebabCase.Text = "kebab-case";
            this.btnKebabCase.UseVisualStyleBackColor = false;
            this.btnKebabCase.Click += new System.EventHandler(this.btnKebabCase_Click);
            // 
            // btnFlatCase
            // 
            this.btnFlatCase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnFlatCase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFlatCase.FlatAppearance.BorderSize = 0;
            this.btnFlatCase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFlatCase.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnFlatCase.ForeColor = System.Drawing.Color.White;
            this.btnFlatCase.Location = new System.Drawing.Point(487, 10);
            this.btnFlatCase.Name = "btnFlatCase";
            this.btnFlatCase.Size = new System.Drawing.Size(80, 28);
            this.btnFlatCase.TabIndex = 5;
            this.btnFlatCase.Text = "flatcase";
            this.btnFlatCase.UseVisualStyleBackColor = false;
            this.btnFlatCase.Click += new System.EventHandler(this.btnFlatCase_Click);
            // 
            // btnConstantCase
            // 
            this.btnConstantCase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnConstantCase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConstantCase.FlatAppearance.BorderSize = 0;
            this.btnConstantCase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConstantCase.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnConstantCase.ForeColor = System.Drawing.Color.White;
            this.btnConstantCase.Location = new System.Drawing.Point(575, 10);
            this.btnConstantCase.Name = "btnConstantCase";
            this.btnConstantCase.Size = new System.Drawing.Size(95, 28);
            this.btnConstantCase.TabIndex = 6;
            this.btnConstantCase.Text = "CONSTANT";
            this.btnConstantCase.UseVisualStyleBackColor = false;
            this.btnConstantCase.Click += new System.EventHandler(this.btnConstantCase_Click);
            // 
            // btnDotCase
            // 
            this.btnDotCase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnDotCase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDotCase.FlatAppearance.BorderSize = 0;
            this.btnDotCase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDotCase.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnDotCase.ForeColor = System.Drawing.Color.White;
            this.btnDotCase.Location = new System.Drawing.Point(678, 10);
            this.btnDotCase.Name = "btnDotCase";
            this.btnDotCase.Size = new System.Drawing.Size(80, 28);
            this.btnDotCase.TabIndex = 7;
            this.btnDotCase.Text = "dot.case";
            this.btnDotCase.UseVisualStyleBackColor = false;
            this.btnDotCase.Click += new System.EventHandler(this.btnDotCase_Click);
            // 
            // panelTextAreas
            // 
            this.panelTextAreas.Controls.Add(this.tableTextAreas);
            this.panelTextAreas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTextAreas.Location = new System.Drawing.Point(10, 10);
            this.panelTextAreas.Name = "panelTextAreas";
            this.panelTextAreas.Padding = new System.Windows.Forms.Padding(5);
            this.panelTextAreas.Size = new System.Drawing.Size(1064, 319);
            this.panelTextAreas.TabIndex = 0;
            // 
            // tableTextAreas
            // 
            this.tableTextAreas.ColumnCount = 3;
            this.tableTextAreas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableTextAreas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableTextAreas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableTextAreas.Controls.Add(this.panelInput, 0, 0);
            this.tableTextAreas.Controls.Add(this.panelMiddle, 1, 0);
            this.tableTextAreas.Controls.Add(this.panelOutput, 2, 0);
            this.tableTextAreas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableTextAreas.Location = new System.Drawing.Point(5, 5);
            this.tableTextAreas.Name = "tableTextAreas";
            this.tableTextAreas.RowCount = 1;
            this.tableTextAreas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableTextAreas.Size = new System.Drawing.Size(1054, 309);
            this.tableTextAreas.TabIndex = 0;
            // 
            // panelInput
            // 
            this.panelInput.Controls.Add(this.txtInput);
            this.panelInput.Controls.Add(this.rbSourceInput);
            this.panelInput.Controls.Add(this.panelInputHeader);
            this.panelInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelInput.Location = new System.Drawing.Point(3, 3);
            this.panelInput.Name = "panelInput";
            this.panelInput.Padding = new System.Windows.Forms.Padding(5);
            this.panelInput.Size = new System.Drawing.Size(491, 303);
            this.panelInput.TabIndex = 0;
            // 
            // txtInput
            // 
            this.txtInput.AcceptsReturn = true;
            this.txtInput.AcceptsTab = true;
            this.txtInput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(240)))));
            this.txtInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtInput.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtInput.Location = new System.Drawing.Point(5, 52);
            this.txtInput.Multiline = true;
            this.txtInput.Name = "txtInput";
            this.txtInput.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtInput.Size = new System.Drawing.Size(481, 246);
            this.txtInput.TabIndex = 0;
            this.txtInput.WordWrap = false;
            // 
            // rbSourceInput
            // 
            this.rbSourceInput.Checked = true;
            this.rbSourceInput.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbSourceInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.rbSourceInput.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.rbSourceInput.ForeColor = System.Drawing.Color.DarkBlue;
            this.rbSourceInput.Location = new System.Drawing.Point(5, 27);
            this.rbSourceInput.Name = "rbSourceInput";
            this.rbSourceInput.Size = new System.Drawing.Size(481, 25);
            this.rbSourceInput.TabIndex = 1;
            this.rbSourceInput.TabStop = true;
            this.rbSourceInput.Text = "● Use as Source";
            // 
            // panelInputHeader
            // 
            this.panelInputHeader.Controls.Add(this.btnInputPaste);
            this.panelInputHeader.Controls.Add(this.btnInputClear);
            this.panelInputHeader.Controls.Add(this.lblInput);
            this.panelInputHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelInputHeader.Location = new System.Drawing.Point(5, 5);
            this.panelInputHeader.Name = "panelInputHeader";
            this.panelInputHeader.Size = new System.Drawing.Size(481, 22);
            this.panelInputHeader.TabIndex = 3;
            // 
            // lblInput
            // 
            this.lblInput.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblInput.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblInput.Location = new System.Drawing.Point(380, 2);
            this.lblInput.Name = "lblInput";
            this.lblInput.Size = new System.Drawing.Size(100, 18);
            this.lblInput.TabIndex = 2;
            this.lblInput.Text = "Input Text:";
            this.lblInput.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnInputClear
            // 
            this.btnInputClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnInputClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInputClear.FlatAppearance.BorderSize = 0;
            this.btnInputClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInputClear.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.btnInputClear.ForeColor = System.Drawing.Color.White;
            this.btnInputClear.Location = new System.Drawing.Point(0, 0);
            this.btnInputClear.Name = "btnInputClear";
            this.btnInputClear.Size = new System.Drawing.Size(50, 20);
            this.btnInputClear.TabIndex = 3;
            this.btnInputClear.Text = "Clear";
            this.btnInputClear.UseVisualStyleBackColor = false;
            this.btnInputClear.Click += new System.EventHandler(this.btnInputClear_Click);
            // 
            // btnInputPaste
            // 
            this.btnInputPaste.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnInputPaste.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInputPaste.FlatAppearance.BorderSize = 0;
            this.btnInputPaste.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInputPaste.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.btnInputPaste.ForeColor = System.Drawing.Color.White;
            this.btnInputPaste.Location = new System.Drawing.Point(55, 0);
            this.btnInputPaste.Name = "btnInputPaste";
            this.btnInputPaste.Size = new System.Drawing.Size(50, 20);
            this.btnInputPaste.TabIndex = 4;
            this.btnInputPaste.Text = "Paste";
            this.btnInputPaste.UseVisualStyleBackColor = false;
            this.btnInputPaste.Click += new System.EventHandler(this.btnInputPaste_Click);
            // 
            // panelMiddle
            // 
            this.panelMiddle.Controls.Add(this.btnSwap);
            this.panelMiddle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMiddle.Location = new System.Drawing.Point(500, 3);
            this.panelMiddle.Name = "panelMiddle";
            this.panelMiddle.Size = new System.Drawing.Size(54, 303);
            this.panelMiddle.TabIndex = 1;
            // 
            // btnSwap
            // 
            this.btnSwap.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSwap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(130)))), ((int)(((byte)(180)))));
            this.btnSwap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSwap.FlatAppearance.BorderSize = 0;
            this.btnSwap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSwap.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.btnSwap.ForeColor = System.Drawing.Color.White;
            this.btnSwap.Location = new System.Drawing.Point(2, 126);
            this.btnSwap.Name = "btnSwap";
            this.btnSwap.Size = new System.Drawing.Size(50, 50);
            this.btnSwap.TabIndex = 0;
            this.btnSwap.Text = "⇄";
            this.btnSwap.UseVisualStyleBackColor = false;
            this.btnSwap.Click += new System.EventHandler(this.btnSwap_Click);
            // 
            // panelOutput
            // 
            this.panelOutput.Controls.Add(this.txtOutput);
            this.panelOutput.Controls.Add(this.rbSourceOutput);
            this.panelOutput.Controls.Add(this.panelOutputHeader);
            this.panelOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelOutput.Location = new System.Drawing.Point(560, 3);
            this.panelOutput.Name = "panelOutput";
            this.panelOutput.Padding = new System.Windows.Forms.Padding(5);
            this.panelOutput.Size = new System.Drawing.Size(491, 303);
            this.panelOutput.TabIndex = 2;
            // 
            // txtOutput
            // 
            this.txtOutput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(255)))), ((int)(((byte)(250)))));
            this.txtOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtOutput.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtOutput.Location = new System.Drawing.Point(5, 52);
            this.txtOutput.Multiline = true;
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.ReadOnly = true;
            this.txtOutput.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtOutput.Size = new System.Drawing.Size(481, 246);
            this.txtOutput.TabIndex = 0;
            this.txtOutput.WordWrap = false;
            // 
            // rbSourceOutput
            // 
            this.rbSourceOutput.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbSourceOutput.Dock = System.Windows.Forms.DockStyle.Top;
            this.rbSourceOutput.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rbSourceOutput.ForeColor = System.Drawing.Color.DarkGreen;
            this.rbSourceOutput.Location = new System.Drawing.Point(5, 27);
            this.rbSourceOutput.Name = "rbSourceOutput";
            this.rbSourceOutput.Size = new System.Drawing.Size(481, 25);
            this.rbSourceOutput.TabIndex = 1;
            this.rbSourceOutput.Text = "○ Use as Source";
            // 
            // panelOutputHeader
            // 
            this.panelOutputHeader.Controls.Add(this.btnOutputCopy);
            this.panelOutputHeader.Controls.Add(this.btnOutputClear);
            this.panelOutputHeader.Controls.Add(this.lblOutput);
            this.panelOutputHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelOutputHeader.Location = new System.Drawing.Point(5, 5);
            this.panelOutputHeader.Name = "panelOutputHeader";
            this.panelOutputHeader.Size = new System.Drawing.Size(481, 22);
            this.panelOutputHeader.TabIndex = 3;
            // 
            // lblOutput
            // 
            this.lblOutput.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOutput.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOutput.Location = new System.Drawing.Point(380, 2);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Size = new System.Drawing.Size(100, 18);
            this.lblOutput.TabIndex = 2;
            this.lblOutput.Text = "Output Text:";
            this.lblOutput.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnOutputClear
            // 
            this.btnOutputClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnOutputClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOutputClear.FlatAppearance.BorderSize = 0;
            this.btnOutputClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOutputClear.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.btnOutputClear.ForeColor = System.Drawing.Color.White;
            this.btnOutputClear.Location = new System.Drawing.Point(0, 0);
            this.btnOutputClear.Name = "btnOutputClear";
            this.btnOutputClear.Size = new System.Drawing.Size(50, 20);
            this.btnOutputClear.TabIndex = 3;
            this.btnOutputClear.Text = "Clear";
            this.btnOutputClear.UseVisualStyleBackColor = false;
            this.btnOutputClear.Click += new System.EventHandler(this.btnOutputClear_Click);
            // 
            // btnOutputCopy
            // 
            this.btnOutputCopy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnOutputCopy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOutputCopy.FlatAppearance.BorderSize = 0;
            this.btnOutputCopy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOutputCopy.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.btnOutputCopy.ForeColor = System.Drawing.Color.White;
            this.btnOutputCopy.Location = new System.Drawing.Point(55, 0);
            this.btnOutputCopy.Name = "btnOutputCopy";
            this.btnOutputCopy.Size = new System.Drawing.Size(50, 20);
            this.btnOutputCopy.TabIndex = 4;
            this.btnOutputCopy.Text = "Copy";
            this.btnOutputCopy.UseVisualStyleBackColor = false;
            this.btnOutputCopy.Click += new System.EventHandler(this.btnOutputCopy_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 561);
            this.Controls.Add(this.panelTextAreas);
            this.Controls.Add(this.panelProgramming);
            this.Controls.Add(this.panelTextFormat);
            this.Controls.Add(this.panelCleanup);
            this.Controls.Add(this.panelActions);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1050, 450);
            this.Name = "MainForm";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Just In Case - Text Case Converter © 2026 (by DNT)";
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.panelActions.ResumeLayout(false);
            this.panelActions.PerformLayout();
            this.panelCleanup.ResumeLayout(false);
            this.panelCleanup.PerformLayout();
            this.panelTextFormat.ResumeLayout(false);
            this.panelTextFormat.PerformLayout();
            this.panelProgramming.ResumeLayout(false);
            this.panelProgramming.PerformLayout();
            this.panelTextAreas.ResumeLayout(false);
            this.tableTextAreas.ResumeLayout(false);
            this.panelInput.ResumeLayout(false);
            this.panelInput.PerformLayout();
            this.panelInputHeader.ResumeLayout(false);
            this.panelMiddle.ResumeLayout(false);
            this.panelOutput.ResumeLayout(false);
            this.panelOutput.PerformLayout();
            this.panelOutputHeader.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        // Panels
        private System.Windows.Forms.Panel panelTextAreas;
        private System.Windows.Forms.Panel panelProgramming;
        private System.Windows.Forms.Panel panelTextFormat;
        private System.Windows.Forms.Panel panelCleanup;
        private System.Windows.Forms.Panel panelActions;
        private System.Windows.Forms.Panel panelInput;
        private System.Windows.Forms.Panel panelOutput;
        private System.Windows.Forms.Panel panelMiddle;
        private System.Windows.Forms.Panel panelInputHeader;
        private System.Windows.Forms.Panel panelOutputHeader;
        private System.Windows.Forms.TableLayoutPanel tableTextAreas;

        // Labels
        private System.Windows.Forms.Label lblInput;
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.Label lblProgramming;
        private System.Windows.Forms.Label lblTextFormat;
        private System.Windows.Forms.Label lblCleanup;
        private System.Windows.Forms.Label lblActions;

        // Status Strip
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblSourceIndicator;

        // Radio Buttons
        private System.Windows.Forms.RadioButton rbSourceInput;
        private System.Windows.Forms.RadioButton rbSourceOutput;

        // Text Boxes
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.TextBox txtOutput;

        // Programming Case Buttons
        private System.Windows.Forms.Button btnCamelCase;
        private System.Windows.Forms.Button btnPascalCase;
        private System.Windows.Forms.Button btnSnakeCase;
        private System.Windows.Forms.Button btnKebabCase;
        private System.Windows.Forms.Button btnFlatCase;
        private System.Windows.Forms.Button btnConstantCase;
        private System.Windows.Forms.Button btnDotCase;

        // Text Formatting Buttons
        private System.Windows.Forms.Button btnUpperCase;
        private System.Windows.Forms.Button btnLowerCase;
        private System.Windows.Forms.Button btnTitleCase;
        private System.Windows.Forms.Button btnSentenceCase;
        private System.Windows.Forms.Button btnAlternateCase;
        private System.Windows.Forms.Button btnInverseCase;

        // Cleanup Buttons
        private System.Windows.Forms.Button btnRemovePunctuation;
        private System.Windows.Forms.Button btnRemoveSpecial;
        private System.Windows.Forms.Button btnRemoveLineBreaks;
        private System.Windows.Forms.Button btnRemoveSpaces;
        private System.Windows.Forms.Button btnDeleteDigits;
        private System.Windows.Forms.Button btnDeleteText;

        // Action Buttons
        private System.Windows.Forms.Button btnUndo;
        private System.Windows.Forms.Button btnRedo;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnSwap;
        private System.Windows.Forms.Button btnTopMost;
        private System.Windows.Forms.Button btnAutoSwitch;
        private System.Windows.Forms.Button btnTheme;

        // Panel Action Buttons
        private System.Windows.Forms.Button btnInputClear;
        private System.Windows.Forms.Button btnInputPaste;
        private System.Windows.Forms.Button btnOutputClear;
        private System.Windows.Forms.Button btnOutputCopy;
    }
}
