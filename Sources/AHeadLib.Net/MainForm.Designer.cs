namespace AHeadLib.Net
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
            this.components = new System.ComponentModel.Container();
            this.menuStripMain = new System.Windows.Forms.MenuStrip();
            this.menuLanguage = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLanguageEnglish = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLanguageChinese = new System.Windows.Forms.ToolStripMenuItem();
            this.tableLayoutMain = new System.Windows.Forms.TableLayoutPanel();
            this.labelInputFile = new System.Windows.Forms.Label();
            this.textBoxInputFile = new System.Windows.Forms.TextBox();
            this.buttonBrowseInput = new System.Windows.Forms.Button();
            this.labelOutputDirectory = new System.Windows.Forms.Label();
            this.textBoxOutputDirectory = new System.Windows.Forms.TextBox();
            this.buttonBrowseOutput = new System.Windows.Forms.Button();
            this.checkBoxBundleOriginalLibrary = new System.Windows.Forms.CheckBox();
            this.groupBoxLog = new System.Windows.Forms.GroupBox();
            this.textBoxLog = new System.Windows.Forms.TextBox();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.linkLabelProject = new System.Windows.Forms.LinkLabel();
            this.buttonGenerate = new System.Windows.Forms.Button();
            this.buttonExit = new System.Windows.Forms.Button();
            this.menuStripMain.SuspendLayout();
            this.tableLayoutMain.SuspendLayout();
            this.groupBoxLog.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            //
            // menuStripMain
            //
            this.menuStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuLanguage});
            this.menuStripMain.Location = new System.Drawing.Point(0, 0);
            this.menuStripMain.Name = "menuStripMain";
            this.menuStripMain.Size = new System.Drawing.Size(920, 24);
            this.menuStripMain.TabIndex = 0;
            this.menuStripMain.Text = "menuStripMain";
            //
            // menuLanguage
            //
            this.menuLanguage.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuLanguageEnglish,
            this.menuLanguageChinese});
            this.menuLanguage.Name = "menuLanguage";
            this.menuLanguage.Size = new System.Drawing.Size(71, 20);
            this.menuLanguage.Text = "Language";
            //
            // menuLanguageEnglish
            //
            this.menuLanguageEnglish.Name = "menuLanguageEnglish";
            this.menuLanguageEnglish.Size = new System.Drawing.Size(180, 22);
            this.menuLanguageEnglish.Text = "English";
            this.menuLanguageEnglish.Click += new System.EventHandler(this.menuLanguageEnglish_Click);
            //
            // menuLanguageChinese
            //
            this.menuLanguageChinese.Name = "menuLanguageChinese";
            this.menuLanguageChinese.Size = new System.Drawing.Size(180, 22);
            this.menuLanguageChinese.Text = "中文";
            this.menuLanguageChinese.Click += new System.EventHandler(this.menuLanguageChinese_Click);
            //
            // tableLayoutMain
            //
            this.tableLayoutMain.ColumnCount = 3;
            this.tableLayoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutMain.Controls.Add(this.labelInputFile, 0, 0);
            this.tableLayoutMain.Controls.Add(this.textBoxInputFile, 1, 0);
            this.tableLayoutMain.Controls.Add(this.buttonBrowseInput, 2, 0);
            this.tableLayoutMain.Controls.Add(this.labelOutputDirectory, 0, 1);
            this.tableLayoutMain.Controls.Add(this.textBoxOutputDirectory, 1, 1);
            this.tableLayoutMain.Controls.Add(this.buttonBrowseOutput, 2, 1);
            this.tableLayoutMain.Controls.Add(this.checkBoxBundleOriginalLibrary, 0, 2);
            this.tableLayoutMain.Controls.Add(this.groupBoxLog, 0, 3);
            this.tableLayoutMain.Controls.Add(this.panelFooter, 0, 4);
            this.tableLayoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutMain.Location = new System.Drawing.Point(0, 24);
            this.tableLayoutMain.Name = "tableLayoutMain";
            this.tableLayoutMain.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.tableLayoutMain.RowCount = 5;
            this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutMain.Size = new System.Drawing.Size(920, 516);
            this.tableLayoutMain.TabIndex = 1;
            this.tableLayoutMain.SetColumnSpan(this.checkBoxBundleOriginalLibrary, 3);
            this.tableLayoutMain.SetColumnSpan(this.groupBoxLog, 3);
            this.tableLayoutMain.SetColumnSpan(this.panelFooter, 3);
            //
            // labelInputFile
            //
            this.labelInputFile.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.labelInputFile.AutoSize = true;
            this.labelInputFile.Location = new System.Drawing.Point(15, 18);
            this.labelInputFile.Margin = new System.Windows.Forms.Padding(3, 8, 8, 8);
            this.labelInputFile.Name = "labelInputFile";
            this.labelInputFile.Size = new System.Drawing.Size(61, 15);
            this.labelInputFile.TabIndex = 0;
            this.labelInputFile.Text = "Input File:";
            //
            // textBoxInputFile
            //
            this.textBoxInputFile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxInputFile.Location = new System.Drawing.Point(120, 15);
            this.textBoxInputFile.Margin = new System.Windows.Forms.Padding(3, 8, 8, 8);
            this.textBoxInputFile.Name = "textBoxInputFile";
            this.textBoxInputFile.Size = new System.Drawing.Size(680, 23);
            this.textBoxInputFile.TabIndex = 1;
            this.textBoxInputFile.TextChanged += new System.EventHandler(this.textBoxInputFile_TextChanged);
            //
            // buttonBrowseInput
            //
            this.buttonBrowseInput.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.buttonBrowseInput.AutoSize = true;
            this.buttonBrowseInput.Location = new System.Drawing.Point(811, 13);
            this.buttonBrowseInput.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.buttonBrowseInput.Name = "buttonBrowseInput";
            this.buttonBrowseInput.Size = new System.Drawing.Size(94, 27);
            this.buttonBrowseInput.TabIndex = 2;
            this.buttonBrowseInput.Text = "Browse...";
            this.buttonBrowseInput.UseVisualStyleBackColor = true;
            this.buttonBrowseInput.Click += new System.EventHandler(this.buttonBrowseInput_Click);
            //
            // labelOutputDirectory
            //
            this.labelOutputDirectory.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.labelOutputDirectory.AutoSize = true;
            this.labelOutputDirectory.Location = new System.Drawing.Point(15, 56);
            this.labelOutputDirectory.Margin = new System.Windows.Forms.Padding(3, 8, 8, 8);
            this.labelOutputDirectory.Name = "labelOutputDirectory";
            this.labelOutputDirectory.Size = new System.Drawing.Size(99, 15);
            this.labelOutputDirectory.TabIndex = 3;
            this.labelOutputDirectory.Text = "Output Directory:";
            //
            // textBoxOutputDirectory
            //
            this.textBoxOutputDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxOutputDirectory.Location = new System.Drawing.Point(120, 53);
            this.textBoxOutputDirectory.Margin = new System.Windows.Forms.Padding(3, 8, 8, 8);
            this.textBoxOutputDirectory.Name = "textBoxOutputDirectory";
            this.textBoxOutputDirectory.Size = new System.Drawing.Size(680, 23);
            this.textBoxOutputDirectory.TabIndex = 4;
            this.textBoxOutputDirectory.TextChanged += new System.EventHandler(this.textBoxOutputDirectory_TextChanged);
            //
            // buttonBrowseOutput
            //
            this.buttonBrowseOutput.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.buttonBrowseOutput.AutoSize = true;
            this.buttonBrowseOutput.Location = new System.Drawing.Point(811, 51);
            this.buttonBrowseOutput.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.buttonBrowseOutput.Name = "buttonBrowseOutput";
            this.buttonBrowseOutput.Size = new System.Drawing.Size(94, 27);
            this.buttonBrowseOutput.TabIndex = 5;
            this.buttonBrowseOutput.Text = "Browse...";
            this.buttonBrowseOutput.UseVisualStyleBackColor = true;
            this.buttonBrowseOutput.Click += new System.EventHandler(this.buttonBrowseOutput_Click);
            //
            // checkBoxBundleOriginalLibrary
            //
            this.checkBoxBundleOriginalLibrary.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.checkBoxBundleOriginalLibrary.AutoSize = true;
            this.checkBoxBundleOriginalLibrary.Checked = true;
            this.checkBoxBundleOriginalLibrary.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxBundleOriginalLibrary.Location = new System.Drawing.Point(15, 86);
            this.checkBoxBundleOriginalLibrary.Margin = new System.Windows.Forms.Padding(3, 4, 3, 8);
            this.checkBoxBundleOriginalLibrary.Name = "checkBoxBundleOriginalLibrary";
            this.checkBoxBundleOriginalLibrary.Size = new System.Drawing.Size(430, 19);
            this.checkBoxBundleOriginalLibrary.TabIndex = 6;
            this.checkBoxBundleOriginalLibrary.Text = "Bundle original DLL as .dll.bak and load it from the proxy directory";
            this.checkBoxBundleOriginalLibrary.UseVisualStyleBackColor = true;
            //
            // groupBoxLog
            //
            this.groupBoxLog.Controls.Add(this.textBoxLog);
            this.groupBoxLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxLog.Location = new System.Drawing.Point(15, 89);
            this.groupBoxLog.Margin = new System.Windows.Forms.Padding(3, 8, 3, 8);
            this.groupBoxLog.Name = "groupBoxLog";
            this.groupBoxLog.Padding = new System.Windows.Forms.Padding(8);
            this.groupBoxLog.Size = new System.Drawing.Size(890, 365);
            this.groupBoxLog.TabIndex = 7;
            this.groupBoxLog.TabStop = false;
            this.groupBoxLog.Text = "Log";
            //
            // textBoxLog
            //
            this.textBoxLog.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxLog.Location = new System.Drawing.Point(8, 24);
            this.textBoxLog.Multiline = true;
            this.textBoxLog.Name = "textBoxLog";
            this.textBoxLog.ReadOnly = true;
            this.textBoxLog.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBoxLog.Size = new System.Drawing.Size(874, 333);
            this.textBoxLog.TabIndex = 0;
            this.textBoxLog.WordWrap = false;
            //
            // panelFooter
            //
            this.panelFooter.Controls.Add(this.linkLabelProject);
            this.panelFooter.Controls.Add(this.buttonGenerate);
            this.panelFooter.Controls.Add(this.buttonExit);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFooter.Location = new System.Drawing.Point(15, 465);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(890, 38);
            this.panelFooter.TabIndex = 8;
            //
            // linkLabelProject
            //
            this.linkLabelProject.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.linkLabelProject.AutoSize = true;
            this.linkLabelProject.Location = new System.Drawing.Point(0, 12);
            this.linkLabelProject.Name = "linkLabelProject";
            this.linkLabelProject.Size = new System.Drawing.Size(246, 15);
            this.linkLabelProject.TabIndex = 0;
            this.linkLabelProject.TabStop = true;
            this.linkLabelProject.Text = "https://github.com/bodong1987/AHeadLib.Net";
            this.linkLabelProject.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabelProject_LinkClicked);
            //
            // buttonGenerate
            //
            this.buttonGenerate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonGenerate.Enabled = false;
            this.buttonGenerate.Location = new System.Drawing.Point(684, 5);
            this.buttonGenerate.Name = "buttonGenerate";
            this.buttonGenerate.Size = new System.Drawing.Size(100, 28);
            this.buttonGenerate.TabIndex = 1;
            this.buttonGenerate.Text = "Generate";
            this.buttonGenerate.UseVisualStyleBackColor = true;
            this.buttonGenerate.Click += new System.EventHandler(this.buttonGenerate_Click);
            //
            // buttonExit
            //
            this.buttonExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonExit.Location = new System.Drawing.Point(790, 5);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(100, 28);
            this.buttonExit.TabIndex = 2;
            this.buttonExit.Text = "Exit";
            this.buttonExit.UseVisualStyleBackColor = true;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(920, 540);
            this.Controls.Add(this.tableLayoutMain);
            this.Controls.Add(this.menuStripMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MainMenuStrip = this.menuStripMain;
            this.MinimumSize = new System.Drawing.Size(760, 460);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AHeadLib.Net v1.3.1.0";
            this.menuStripMain.ResumeLayout(false);
            this.menuStripMain.PerformLayout();
            this.tableLayoutMain.ResumeLayout(false);
            this.tableLayoutMain.PerformLayout();
            this.groupBoxLog.ResumeLayout(false);
            this.groupBoxLog.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripMain;
        private System.Windows.Forms.ToolStripMenuItem menuLanguage;
        private System.Windows.Forms.ToolStripMenuItem menuLanguageEnglish;
        private System.Windows.Forms.ToolStripMenuItem menuLanguageChinese;
        private System.Windows.Forms.TableLayoutPanel tableLayoutMain;
        private System.Windows.Forms.Label labelInputFile;
        private System.Windows.Forms.TextBox textBoxInputFile;
        private System.Windows.Forms.Button buttonBrowseInput;
        private System.Windows.Forms.Label labelOutputDirectory;
        private System.Windows.Forms.TextBox textBoxOutputDirectory;
        private System.Windows.Forms.Button buttonBrowseOutput;
        private System.Windows.Forms.CheckBox checkBoxBundleOriginalLibrary;
        private System.Windows.Forms.GroupBox groupBoxLog;
        private System.Windows.Forms.TextBox textBoxLog;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.LinkLabel linkLabelProject;
        private System.Windows.Forms.Button buttonGenerate;
        private System.Windows.Forms.Button buttonExit;
    }
}
