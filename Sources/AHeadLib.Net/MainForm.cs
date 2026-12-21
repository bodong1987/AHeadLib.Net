using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.CodeAnalysis.CSharp;
using System.Reflection;

namespace AHeadLib.Net
{
    public partial class MainForm : Form
    {
        private const string ProjectUrl = "https://github.com/bodong1987/AHeadLib.Net";
        private string _fileVersion = "1.3.1.0";

        public MainForm()
        {
            InitializeComponent();
            LoadApplicationIcon();
            ApplyLanguage();
            LocalizationManager.LanguageChanged += LocalizationManager_LanguageChanged;

#if DEBUG
            textBoxInputFile.Text = @"C:\Windows\System32\winmm.dll";
            textBoxOutputDirectory.Text = Path.Combine(Path.GetTempPath(), "AHeadLib.Net");

            try
            {
                if (!Directory.Exists(textBoxOutputDirectory.Text))
                {
                    Directory.CreateDirectory(textBoxOutputDirectory.Text);
                }
            }
            catch
            {
                // ignored
            }
#endif
            try
            {
                var filePath = Assembly.GetExecutingAssembly().Location;
                var fileVersionInfo = FileVersionInfo.GetVersionInfo(filePath);
                if (!string.IsNullOrEmpty(fileVersionInfo.FileVersion))
                {
                    _fileVersion = fileVersionInfo.FileVersion;
                }
            }
            catch
            {
                // ignored
            }

            UpdateWindowTitle();
            RefreshGenerateButtonState();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            LocalizationManager.LanguageChanged -= LocalizationManager_LanguageChanged;
            base.OnFormClosed(e);
        }

        private void LoadApplicationIcon()
        {
            try
            {
                var icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if (icon != null)
                {
                    Icon = icon;
                }
            }
            catch
            {
                // ignored
            }
        }

        private void LocalizationManager_LanguageChanged(object sender, EventArgs e)
        {
            ApplyLanguage();
        }

        private void ApplyLanguage()
        {
            menuLanguage.Text = LocalizationManager.T("MenuLanguage");
            menuLanguageEnglish.Text = LocalizationManager.T("LanguageEnglish");
            menuLanguageChinese.Text = LocalizationManager.T("LanguageChinese");
            menuLanguageEnglish.Checked = LocalizationManager.CurrentLanguageCode == LocalizationManager.EnglishCode;
            menuLanguageChinese.Checked = LocalizationManager.CurrentLanguageCode == LocalizationManager.ChineseCode;

            labelInputFile.Text = LocalizationManager.T("InputFile");
            labelOutputDirectory.Text = LocalizationManager.T("OutputDirectory");
            checkBoxBundleOriginalLibrary.Text = LocalizationManager.T("BundleOriginalLibrary");
            buttonBrowseInput.Text = LocalizationManager.T("Browse");
            buttonBrowseOutput.Text = LocalizationManager.T("Browse");
            groupBoxLog.Text = LocalizationManager.T("Log");
            buttonGenerate.Text = LocalizationManager.T("Generate");
            buttonExit.Text = LocalizationManager.T("Exit");
            UpdateWindowTitle();
        }

        private void UpdateWindowTitle()
        {
            Text = LocalizationManager.T("WindowTitleFormat", _fileVersion);
        }

        private void menuLanguageEnglish_Click(object sender, EventArgs e)
        {
            LocalizationManager.SetLanguage(LocalizationManager.EnglishCode);
        }

        private void menuLanguageChinese_Click(object sender, EventArgs e)
        {
            LocalizationManager.SetLanguage(LocalizationManager.ChineseCode);
        }

        private void buttonBrowseInput_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = LocalizationManager.T("SelectDllTitle");
                dlg.Filter = LocalizationManager.T("DllFilter");
                dlg.CheckFileExists = true;
                dlg.CheckPathExists = true;
                dlg.Multiselect = false;

                if (!string.IsNullOrEmpty(textBoxInputFile.Text))
                {
                    try
                    {
                        dlg.InitialDirectory = Path.GetDirectoryName(textBoxInputFile.Text);
                        dlg.FileName = Path.GetFileName(textBoxInputFile.Text);
                    }
                    catch
                    {
                        // ignored
                    }
                }

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    textBoxInputFile.Text = dlg.FileName;
                }
            }
        }

        private void buttonBrowseOutput_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = LocalizationManager.T("SelectFolderTitle");
                dlg.ShowNewFolderButton = true;

                if (!string.IsNullOrEmpty(textBoxOutputDirectory.Text) && Directory.Exists(textBoxOutputDirectory.Text))
                {
                    dlg.SelectedPath = textBoxOutputDirectory.Text;
                }

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    textBoxOutputDirectory.Text = dlg.SelectedPath;
                }
            }
        }

        private void RefreshGenerateButtonState()
        {
            buttonGenerate.Enabled =
                !string.IsNullOrEmpty(textBoxInputFile.Text) && File.Exists(textBoxInputFile.Text) &&
                !string.IsNullOrEmpty(textBoxOutputDirectory.Text) && Directory.Exists(textBoxOutputDirectory.Text);
        }

        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            if (!File.Exists(textBoxInputFile.Text))
            {
                ShowError(LocalizationManager.T("InputFileMissing"));
                return;
            }

            if (!Directory.Exists(textBoxOutputDirectory.Text))
            {
                ShowError(LocalizationManager.T("OutputDirectoryMissing"));
                return;
            }

            try
            {
                var exportNames = DllExportInfo.ReadFromFile(textBoxInputFile.Text);

                if (exportNames == null)
                {
                    ShowError(LocalizationManager.T("FailedGetExportTable"));
                    return;
                }

                var names = exportNames.ToList();
                names.RemoveAll(x =>
                {
                    if (string.IsNullOrEmpty(x) || !SyntaxFacts.IsValidIdentifier(x) || x.Contains("@"))
                    {
                        Log(LocalizationManager.T("SkipSymbol", x ?? string.Empty));
                        return true;
                    }

                    return false;
                });

                Log(LocalizationManager.T("ExportCount", names.Count));

                var generator = new VsProjectGenerator(
                    textBoxOutputDirectory.Text,
                    Path.GetFileName(textBoxInputFile.Text),
                    names,
                    textBoxInputFile.Text,
                    checkBoxBundleOriginalLibrary.Checked);
                generator.Write();

                if (checkBoxBundleOriginalLibrary.Checked)
                {
                    Log(LocalizationManager.T("CopiedOriginalLibrary", generator.BundledLibraryFileName));
                }

                Log(LocalizationManager.T("WriteFinished"));
            }
            catch (Exception ex)
            {
                Log(LocalizationManager.T("GenerateFailed", ex.Message));
                ShowError(LocalizationManager.T("GenerateFailed", ex.Message));
            }
        }

        private void textBoxInputFile_TextChanged(object sender, EventArgs e)
        {
            RefreshGenerateButtonState();
        }

        private void textBoxOutputDirectory_TextChanged(object sender, EventArgs e)
        {
            RefreshGenerateButtonState();
        }

        private void Log(string message)
        {
            textBoxLog.AppendText(message + Environment.NewLine);
        }

        private void ShowError(string message)
        {
            MessageBox.Show(this, message, LocalizationManager.T("ErrorTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void linkLabelProject_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                Process.Start(ProjectUrl);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
    }
}
