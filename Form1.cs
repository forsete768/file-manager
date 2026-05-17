using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;

namespace FileManagerGUI
{
    public partial class Form1 : Form
    {
        private string currentPath;
        private ListBox fileListBox;
        private Label pathLabel;
        private TextBox renameBox;

        public Form1()
        {
            currentPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            InitializeComponent();
            CreateUI();
        }

        private void CreateUI()
        {
            this.Text = "🗂️ Filhanterare Pro";
            this.Size = new Size(900, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240);

            pathLabel = new Label
            {
                Text = currentPath,
                Dock = DockStyle.Top,
                Height = 35,
                Padding = new Padding(10),
                BackColor = Color.FromArgb(50, 120, 200),
                ForeColor = Color.White,
                Font = new Font("Arial", 11, FontStyle.Bold)
            };
            this.Controls.Add(pathLabel);

            Panel searchPanel = new Panel { Dock = DockStyle.Top, Height = 45, Padding = new Padding(10), BackColor = Color.White };
            Label searchLabel = new Label { Text = "Sök:", Left = 10, Top = 12, Width = 40, Font = new Font("Arial", 10) };
            TextBox searchBox = new TextBox { Left = 60, Top = 10, Width = 350, Height = 25, Font = new Font("Arial", 10) };
            Button searchBtn = new Button { Text = "🔍 Sök", Left = 420, Top = 10, Width = 70, Height = 25, BackColor = Color.FromArgb(50, 120, 200), ForeColor = Color.White, Font = new Font("Arial", 9), FlatStyle = FlatStyle.Flat };
            searchBtn.Click += (s, e) => SearchFiles(searchBox.Text);

            searchPanel.Controls.Add(searchLabel);
            searchPanel.Controls.Add(searchBox);
            searchPanel.Controls.Add(searchBtn);
            this.Controls.Add(searchPanel);

            fileListBox = new ListBox { Dock = DockStyle.Fill, BackColor = Color.White, Font = new Font("Arial", 10) };
            fileListBox.DoubleClick += (s, e) => OpenItem();
            this.Controls.Add(fileListBox);

            Panel buttonPanel = new Panel { Dock = DockStyle.Bottom, Height = 160, BackColor = Color.FromArgb(250, 250, 250), Padding = new Padding(10) };

            Button upBtn = CreateButton("⬆️ Upp", 10, 10);
            upBtn.Click += (s, e) => GoUp();

            Button copyBtn = CreateButton("📋 Kopiera", 95, 10);
            copyBtn.Click += (s, e) => CopyFile();

            Button moveBtn = CreateButton("✂️ Flytta", 180, 10);
            moveBtn.Click += (s, e) => MoveFile();

            Button deleteBtn = CreateButton("🗑️ Bort", 265, 10);
            deleteBtn.Click += (s, e) => DeleteFile();

            Button renameBtn = CreateButton("✏️ Namn", 340, 10);
            renameBtn.Click += (s, e) => RenameFile();

            Label renameLabel = new Label { Text = "Nytt namn:", Left = 10, Top = 55, Width = 70, Font = new Font("Arial", 9) };
            renameBox = new TextBox { Left = 90, Top = 52, Width = 400, Height = 25, Font = new Font("Arial", 10) };

            buttonPanel.Controls.Add(upBtn);
            buttonPanel.Controls.Add(copyBtn);
            buttonPanel.Controls.Add(moveBtn);
            buttonPanel.Controls.Add(deleteBtn);
            buttonPanel.Controls.Add(renameBtn);
            buttonPanel.Controls.Add(renameLabel);
            buttonPanel.Controls.Add(renameBox);

            this.Controls.Add(buttonPanel);
            LoadFiles();
        }

        private Button CreateButton(string text, int x, int y)
        {
            return new Button { Text = text, Left = x, Top = y, Width = 75, Height = 30, BackColor = Color.FromArgb(50, 120, 200), ForeColor = Color.White, Font = new Font("Arial", 9), FlatStyle = FlatStyle.Flat };
        }

        private void LoadFiles()
        {
            fileListBox.Items.Clear();
            pathLabel.Text = currentPath;
            try
            {
                fileListBox.Items.Add("📁 [..] Upp");
                foreach (var dir in Directory.GetDirectories(currentPath))
                    fileListBox.Items.Add($"📁 {Path.GetFileName(dir)}");
                foreach (var file in Directory.GetFiles(currentPath))
                {
                    var info = new FileInfo(file);
                    fileListBox.Items.Add($"📄 {Path.GetFileName(file)} ({FormatSize(info.Length)})");
                }
            }
            catch { MessageBox.Show("Åtkomst nekad!"); }
        }

        private void OpenItem()
        {
            if (fileListBox.SelectedItem == null) return;
            string item = fileListBox.SelectedItem.ToString();
            if (item.Contains("[..")) { GoUp(); }
            else if (item.StartsWith("📁"))
            {
                string folder = item.Substring(2).Trim();
                currentPath = Path.Combine(currentPath, folder);
                LoadFiles();
            }
        }

        private void GoUp() { var parent = Directory.GetParent(currentPath); if (parent != null) { currentPath = parent.FullName; LoadFiles(); } }

        private void CopyFile()
        {
            if (fileListBox.SelectedItem == null || !fileListBox.SelectedItem.ToString().StartsWith("📄")) return;
            string name = fileListBox.SelectedItem.ToString().Substring(2).Split('(')[0].Trim();
            string src = Path.Combine(currentPath, name);
            string dst = Path.Combine(currentPath, Path.GetFileNameWithoutExtension(name) + "_copy" + Path.GetExtension(name));
            try { File.Copy(src, dst); MessageBox.Show("✓ Kopierad!"); LoadFiles(); }
            catch (Exception ex) { MessageBox.Show($"Fel: {ex.Message}"); }
        }

        private void MoveFile()
        {
            if (fileListBox.SelectedItem == null || !fileListBox.SelectedItem.ToString().StartsWith("📄")) return;
            string name = fileListBox.SelectedItem.ToString().Substring(2).Split('(')[0].Trim();
            string src = Path.Combine(currentPath, name);
            using (FolderBrowserDialog d = new FolderBrowserDialog()) { if (d.ShowDialog() == DialogResult.OK) { try { File.Move(src, Path.Combine(d.SelectedPath, name), true); MessageBox.Show("✓ Flyttad!"); LoadFiles(); } catch (Exception ex) { MessageBox.Show($"Fel: {ex.Message}"); } } }
        }

        private void DeleteFile()
        {
            if (fileListBox.SelectedItem == null || !fileListBox.SelectedItem.ToString().StartsWith("📄")) return;
            string name = fileListBox.SelectedItem.ToString().Substring(2).Split('(')[0].Trim();
            if (MessageBox.Show($"Ta bort '{name}'?", "Bekräfta", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try { File.Delete(Path.Combine(currentPath, name)); MessageBox.Show("✓ Borttagen!"); LoadFiles(); }
                catch (Exception ex) { MessageBox.Show($"Fel: {ex.Message}"); }
            }
        }

        private void RenameFile()
        {
            if (fileListBox.SelectedItem == null || string.IsNullOrEmpty(renameBox.Text)) { MessageBox.Show("Välj fil och skriv namn!"); return; }
            string item = fileListBox.SelectedItem.ToString();
            if (!item.StartsWith("📄")) return;
            string oldName = item.Substring(2).Split('(')[0].Trim();
            string oldPath = Path.Combine(currentPath, oldName);
            string newPath = Path.Combine(currentPath, renameBox.Text);
            try { File.Move(oldPath, newPath); MessageBox.Show("✓ Namnändrad!"); renameBox.Clear(); LoadFiles(); }
            catch (Exception ex) { MessageBox.Show($"Fel: {ex.Message}"); }
        }

        private void SearchFiles(string pattern)
        {
            if (string.IsNullOrEmpty(pattern)) { LoadFiles(); return; }
            try
            {
                fileListBox.Items.Clear();
                var files = Directory.GetFiles(currentPath, $"*{pattern}*", SearchOption.AllDirectories).Take(50);
                if (files.Count() == 0) fileListBox.Items.Add("❌ Ingen hittad!");
                else foreach (var f in files) { var info = new FileInfo(f); fileListBox.Items.Add($"📄 {Path.GetFileName(f)} ({FormatSize(info.Length)})"); }
            }
            catch { MessageBox.Show("Åtkomst nekad!"); }
        }

        private static string FormatSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1) { order++; len = len / 1024; }
            return $"{len:0.##} {sizes[order]}";
        }
    }
}