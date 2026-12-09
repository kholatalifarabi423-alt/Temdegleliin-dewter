using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Diagnostics;

namespace Form1
{
    public partial class Form1 : Form
    {
        private int _noteCounter = 1;
        private string _lastSearchText = "";
        private int _lastSearchIndex = 0;

        public Form1()
        {
            InitializeComponent();

            төлөвийнМөрToolStripMenuItem.Checked = true;
            мөрТаслахToolStripMenuItem.Checked = true;

            tabNotes.TabPages.Clear();
            CreateNewTab("Тэмдэглэл" + _noteCounter++);
            HookToolbarEvents();
        }

        private void HookToolbarEvents()
        {
            newToolStripButton.Click += (s, e) => CreateNewTab("Тэмдэглэл" + _noteCounter++);
            openToolStripButton.Click += (s, e) => нээхToolStripMenuItem_Click_1(s, e);
            saveToolStripButton.Click += (s, e) => хадгалахToolStripMenuItem_Click_1(s, e);
            cutToolStripButton.Click += (s, e) => CutText();
            copyToolStripButton.Click += (s, e) => CopyText();
            pasteToolStripButton.Click += (s, e) => PasteText();
            helpToolStripButton.Click += (s, e) => aboutToolStripMenuItem_Click_1(s, e);
        }

        private void CreateNewTab(string title, string content = "")
        {
            TabPage tab = new TabPage(title);
            tab.Tag = null;

            RichTextBox rtb = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12),
                Text = content,
                BorderStyle = BorderStyle.None,
                WordWrap = true
            };

            rtb.TextChanged += Rtb_TextChanged;
            rtb.SelectionChanged += Rtb_SelectionChanged;

            tab.Controls.Add(rtb);
            tabNotes.TabPages.Add(tab);
            tabNotes.SelectedTab = tab;
            UpdatePosition(rtb);
        }

        private RichTextBox GetActiveRichTextBox()
        {
            if (tabNotes.SelectedTab == null) return null;
            foreach (Control ctrl in tabNotes.SelectedTab.Controls)
            {
                if (ctrl is RichTextBox rtb) return rtb;
            }
            return null;
        }

        private void Rtb_TextChanged(object sender, EventArgs e)
        {
            TabPage currentTab = tabNotes.SelectedTab;
            if (currentTab != null && !currentTab.Text.EndsWith("*"))
            {
                currentTab.Text += "*";
            }
        }

        private void Rtb_SelectionChanged(object sender, EventArgs e)
        {
            if (sender is RichTextBox rtb)
            {
                UpdatePosition(rtb);
            }
        }

        private void UpdatePosition(RichTextBox rtb)
        {
            int index = rtb.SelectionStart;
            int line = rtb.GetLineFromCharIndex(index) + 1;
            int firstCharIndex = rtb.GetFirstCharIndexFromLine(line - 1);
            int col = index - firstCharIndex + 1;

            lblPosition.Text = $"Мөр: {line}  Багана: {col}  Line: {line}";
        }

        private void шинэToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateNewTab("Тэмдэглэл" + _noteCounter++);
        }

        private void нээхToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Бүх дэмжигдэх файл|*.rtf;*.txt;*.png;*.jpg;*.jpeg;*.bmp|Зураг (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|Rich Text (*.rtf)|*.rtf|Текст файл (*.txt)|*.txt|Бүх файл (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string ext = Path.GetExtension(ofd.FileName).ToLower();
                    string fileName = Path.GetFileName(ofd.FileName);

                    if (ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".bmp")
                    {
                        RichTextBox activeRtb = GetActiveRichTextBox();
                        if (activeRtb == null) return;

                        using (Image img = Image.FromFile(ofd.FileName))
                        {
                            Clipboard.SetImage(img);
                            activeRtb.Focus();
                            activeRtb.Paste();
                        }

                        lblStatus.Text = "Зураг оруулсан: " + fileName;
                        return;
                    }

                    CreateNewTab(fileName);
                    RichTextBox rtb = GetActiveRichTextBox();
                    if (rtb == null) return;

                    if (ext == ".rtf")
                        rtb.LoadFile(ofd.FileName, RichTextBoxStreamType.RichText);
                    else
                        rtb.Text = File.ReadAllText(ofd.FileName);

                    tabNotes.SelectedTab.Tag = ofd.FileName;
                    tabNotes.SelectedTab.Text = fileName;
                    lblStatus.Text = "Нээгдсэн: " + fileName;
                }
            }
        }

        private void хадгалахToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            SaveCurrentTab(false);
        }

        private void өөрНэрээрХадгалахToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            SaveCurrentTab(true);
        }

        private void SaveCurrentTab(bool forceSaveAs)
        {
            TabPage currentTab = tabNotes.SelectedTab;
            RichTextBox rtb = GetActiveRichTextBox();
            if (currentTab == null || rtb == null) return;

            string filePath = currentTab.Tag as string;

            if (forceSaveAs || string.IsNullOrEmpty(filePath))
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Rich Text (*.rtf)|*.rtf|Текст файл (*.txt)|*.txt";
                    sfd.FileName = currentTab.Text.TrimEnd('*');

                    if (sfd.ShowDialog() != DialogResult.OK) return;
                    filePath = sfd.FileName;
                }
            }

            if (Path.GetExtension(filePath).ToLower() == ".rtf")
                rtb.SaveFile(filePath, RichTextBoxStreamType.RichText);
            else
                File.WriteAllText(filePath, rtb.Text);

            currentTab.Tag = filePath;
            currentTab.Text = Path.GetFileName(filePath);
            lblStatus.Text = "Хадгалагдсан";
        }

        private void гToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void UndoText()
        {
            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb != null && rtb.CanUndo)
            {
                rtb.Undo();
                lblStatus.Text = "Буцаасан";
            }
        }

        private void RedoText()
        {
            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb != null && rtb.CanRedo)
            {
                rtb.Redo();
                lblStatus.Text = "Давтсан";
            }
        }

        private void CutText()
        {
            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb != null && rtb.SelectionLength > 0)
            {
                rtb.Cut();
                lblStatus.Text = "Хайчилсан";
            }
        }

        private void CopyText()
        {
            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb != null && rtb.SelectionLength > 0)
            {
                rtb.Copy();
                lblStatus.Text = "Хуулсан";
            }
        }

        private void PasteText()
        {
            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb != null && Clipboard.ContainsText())
            {
                rtb.Paste();
                lblStatus.Text = "Буулгасан";
            }
        }

        private void SelectAllText()
        {
            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb != null)
            {
                rtb.SelectAll();
                rtb.Focus();
            }
        }

        private void FindTextPrompt()
        {
            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb == null) return;

            string query = PromptForText("Хайх үг", "Хайх үгээ оруулна уу:", _lastSearchText);
            if (string.IsNullOrEmpty(query)) return;

            if (query != _lastSearchText)
            {
                _lastSearchText = query;
                _lastSearchIndex = 0;
            }

            int foundIndex = rtb.Find(_lastSearchText, _lastSearchIndex, RichTextBoxFinds.None);
            if (foundIndex >= 0)
            {
                rtb.Focus();
                rtb.Select(foundIndex, _lastSearchText.Length);
                rtb.ScrollToCaret();
                _lastSearchIndex = foundIndex + _lastSearchText.Length;
                lblStatus.Text = $"Олдсон: \"{_lastSearchText}\"";
            }
            else
            {
                _lastSearchIndex = 0;
                MessageBox.Show($"\"{_lastSearchText}\" гэсэн үг олдсонгүй.", "Хайх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private string PromptForText(string title, string labelText, string defaultValue)
        {
            using (Form prompt = new Form())
            {
                prompt.Width = 360;
                prompt.Height = 150;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.Text = title;
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.MinimizeBox = false;
                prompt.MaximizeBox = false;

                Label lbl = new Label { Left = 14, Top = 14, Width = 320, Text = labelText };
                TextBox txt = new TextBox { Left = 14, Top = 38, Width = 316, Text = defaultValue };
                Button btnOk = new Button { Text = "Хайх", Left = 170, Width = 75, Top = 72, DialogResult = DialogResult.OK };
                Button btnCancel = new Button { Text = "Болих", Left = 255, Width = 75, Top = 72, DialogResult = DialogResult.Cancel };

                btnOk.Click += (s, e) => prompt.Close();
                btnCancel.Click += (s, e) => prompt.Close();

                prompt.Controls.Add(lbl);
                prompt.Controls.Add(txt);
                prompt.Controls.Add(btnOk);
                prompt.Controls.Add(btnCancel);
                prompt.AcceptButton = btnOk;
                prompt.CancelButton = btnCancel;

                return prompt.ShowDialog(this) == DialogResult.OK ? txt.Text : null;
            }
        }

        private void ToggleStatusBar(bool visible)
        {
            statusStrip1.Visible = visible;
        }

        private void ToggleWordWrap(bool wrap)
        {
            foreach (TabPage tab in tabNotes.TabPages)
            {
                foreach (Control ctrl in tab.Controls)
                {
                    if (ctrl is RichTextBox rtb)
                    {
                        rtb.WordWrap = wrap;
                    }
                }
            }
        }

        private void ChangeZoom(float delta)
        {
            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb == null) return;

            float newSize = Math.Max(8f, Math.Min(48f, rtb.Font.Size + delta));
            rtb.Font = new Font(rtb.Font.FontFamily, newSize, rtb.Font.Style);
            lblStatus.Text = $"Үсгийн хэмжээ: {newSize}pt";
        }

        private void ResetZoom()
        {
            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb == null) return;

            rtb.Font = new Font("Segoe UI", 12f, rtb.Font.Style);
            lblStatus.Text = "Үсгийн хэмжээ: 12pt";
        }

        private void aboutToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            using (AboutForm about = new AboutForm())
            {
                about.StartPosition = FormStartPosition.CenterParent;
                about.ShowDialog(this);
            }
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {
            CreateNewTab("Тэмдэглэл" + _noteCounter++);
        }

        private void буцаахToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UndoText();
        }

        private void давтахToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RedoText();
        }

        private void хайчлахToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CutText();
        }

        private void хуулахToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CopyText();
        }

        private void буулгахToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PasteText();
        }

        private void бүгдийгСонгохToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SelectAllText();
        }

        private void хайхToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FindTextPrompt();
        }

        private void төлөвийнМөрToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem item = sender as ToolStripMenuItem;
            bool isChecked = item != null ? !item.Checked : !statusStrip1.Visible;
            if (item != null) item.Checked = isChecked;
            ToggleStatusBar(isChecked);
        }

        private void мөрТаслахToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem item = sender as ToolStripMenuItem;
            RichTextBox rtb = GetActiveRichTextBox();
            bool isChecked = item != null ? !item.Checked : (rtb != null ? !rtb.WordWrap : true);
            if (item != null) item.Checked = isChecked;
            ToggleWordWrap(isChecked);
        }

        private void томруулахToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangeZoom(2f);
        }

        private void жижигрүүлэхToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangeZoom(-2f);
        }

        private void анхнаХэмжээToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ResetZoom();
        }

        private void OpenUrl(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
                lblStatus.Text = "Нээсэн: " + url;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Вэб хуудас нээхэд алдаа гарлаа: " + ex.Message, "Алдаа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void googleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenUrl("https://www.google.com");
        }

        private void youTubeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenUrl("https://www.youtube.com");
        }

        private void eMongoliaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenUrl("https://e-mongolia.mn");
        }

        private void CloseCurrentTab()
        {
            if (tabNotes.TabPages.Count == 0) return;

            int index = tabNotes.SelectedIndex;
            if (index < 0) return;

            tabNotes.TabPages.RemoveAt(index);

            if (tabNotes.TabPages.Count == 0)
            {
                CreateNewTab("Тэмдэглэл" + _noteCounter++);
            }
            else
            {
                tabNotes.SelectedIndex = Math.Min(index, tabNotes.TabPages.Count - 1);
            }

            lblStatus.Text = "Таб хаагдсан";
        }

        private void CloseAllTabs()
        {
            tabNotes.TabPages.Clear();
            CreateNewTab("Тэмдэглэл" + _noteCounter++);
            lblStatus.Text = "Бүх таб хаагдсан";
        }

        private void шинэТабToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateNewTab("Тэмдэглэл" + _noteCounter++);
        }

        private void табХаахToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseCurrentTab();
        }

        private void бүхТабыгХаахToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseAllTabs();
        }

        private void огнооЦагОруулахToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InsertDateTime();
        }

        private void InsertDateTime()
        {
            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb == null) return;

            string stamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            rtb.SelectedText = stamp;
            lblStatus.Text = "Огноо, цаг оруулсан";
        }

        private void ShowTextStats()
        {
            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb == null) return;

            string text = rtb.Text;
            int charCount = text.Length;
            int wordCount = string.IsNullOrWhiteSpace(text)
                ? 0
                : text.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
            int lineCount = rtb.Lines.Length;

            MessageBox.Show(
                $"Мөрийн тоо: {lineCount}\nҮгийн тоо: {wordCount}\nТэмдэгтийн тоо: {charCount}",
                "Үг, тэмдэгтийн тоо",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void үгТэмдэгтийнТооToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTextStats();
        }

        private void хэрэглэгчийнМэдээлэлToolStripMenuItem_Click(object sender, EventArgs e)
        {
            aboutToolStripMenuItem_Click_1(sender, e);
        }
    }
}