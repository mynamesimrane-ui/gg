using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using QuorumAPI;

namespace MazloExecutor
{
    public partial class Form1 : Form
    {
        private QuorumModule? api;
        private static readonly HttpClient _http = new();
        private int scriptCount = 1;
        private bool isInjected = false;
        private bool isHighlighting = false;
        private RichTextBox activeEditor;
        private Button activeTabBtn;
        private readonly Dictionary<Button, RichTextBox> tabEditors = new();
        private readonly FlowLayoutPanel flowClients = new();
        private readonly System.Windows.Forms.Timer autoSaveTimer = new() { Interval = 1200 };

        // Root data folder: ...\MazloExecutor_Data\ (contains workspace, scripts, bin)
        private string DataRootDir => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MazloExecutor_Data");
        private string WorkspaceDir => Path.Combine(DataRootDir, "workspace");
        private string ScriptsDir => Path.Combine(DataRootDir, "scripts");
        private string BinDir => Path.Combine(DataRootDir, "bin");
        private string LastSessionFile => Path.Combine(DataRootDir, "last_session.lua");

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        public Form1()
        {
            InitializeComponent();
            FormClosed += (s, e) =>
            {
                SaveLastSession();
                Environment.Exit(0);
            };

            activeEditor = richTextBox1;
            activeTabBtn = btnTabScript1;
            tabEditors[btnTabScript1] = richTextBox1;

            SetupRichClientsContainer();
            AttachEditorFeatures(richTextBox1);
            ApplyRoundedCorners();

            autoSaveTimer.Tick += (s, e) =>
            {
                autoSaveTimer.Stop();
                AutoSaveCurrentScript();
                SaveLastSession();
            };

            try
            {
                EnsureFolders();
                RestoreLastSession();
                HighlightLua(richTextBox1);

                api = new QuorumModule();
                api.SetBase("Rosemary");

                _ = RefreshClientsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Startup Error");
            }
        }

        private void SetupRichClientsContainer()
        {
            listClients.Visible = false;

            flowClients.BackColor = Color.FromArgb(14, 14, 18);
            flowClients.Dock = DockStyle.Fill;
            flowClients.AutoScroll = true;
            flowClients.FlowDirection = FlowDirection.TopDown;
            flowClients.WrapContents = false;
            flowClients.Padding = new Padding(6);

            clientsPanel.Controls.Add(flowClients);
            flowClients.BringToFront();
        }

        private void EnsureFolders()
        {
            Directory.CreateDirectory(DataRootDir);
            Directory.CreateDirectory(WorkspaceDir);
            Directory.CreateDirectory(ScriptsDir);
            Directory.CreateDirectory(BinDir);

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.CreateDirectory(Path.Combine(baseDir, "workspace"));
            Directory.CreateDirectory(Path.Combine(baseDir, "Bin", "workspace"));

            string welcomeScript = Path.Combine(ScriptsDir, "Welcome.lua");
            if (!File.Exists(welcomeScript))
            {
                File.WriteAllText(welcomeScript, "-- Scripts you paste or run are auto-saved in MazloExecutor_Data\\scripts\nprint(identifyexecutor())\n");
            }

            string antiAfkScript = Path.Combine(ScriptsDir, "AntiAFK.lua");
            if (!File.Exists(antiAfkScript))
            {
                File.WriteAllText(antiAfkScript,
                    "local Players = game:GetService('Players')\n" +
                    "local VirtualUser = game:GetService('VirtualUser')\n" +
                    "local lp = Players.LocalPlayer or Players.PlayerAdded:Wait()\n" +
                    "lp.Idled:Connect(function()\n" +
                    "    VirtualUser:CaptureController()\n" +
                    "    VirtualUser:ClickButton2(Vector2.new())\n" +
                    "end)\n" +
                    "print('[MazloExecutor] Anti-AFK Enabled!')\n");
            }
        }

        private void SaveLastSession()
        {
            try
            {
                EnsureFolders();
                File.WriteAllText(LastSessionFile, activeEditor.Text);
            }
            catch { }
        }

        private void RestoreLastSession()
        {
            try
            {
                if (File.Exists(LastSessionFile))
                {
                    string savedCode = File.ReadAllText(LastSessionFile);
                    if (!string.IsNullOrWhiteSpace(savedCode))
                    {
                        richTextBox1.Text = savedCode;
                    }
                }
            }
            catch { }
        }

        private void AutoSaveCurrentScript()
        {
            try
            {
                string code = activeEditor.Text.Trim();
                if (string.IsNullOrWhiteSpace(code) || code == "print(\"hi\")") return;

                EnsureFolders();

                string fileName = BuildSmartScriptFileName(code);
                string fullPath = Path.Combine(ScriptsDir, fileName);

                File.WriteAllText(fullPath, activeEditor.Text);
            }
            catch { }
        }

        private string BuildSmartScriptFileName(string code)
        {
            Match urlMatch = Regex.Match(code, @"https?://[^\s'""\)]+", RegexOptions.IgnoreCase);
            if (urlMatch.Success && Uri.TryCreate(urlMatch.Value, UriKind.Absolute, out Uri? uri))
            {
                string lastSegment = uri.Segments.LastOrDefault()?.Trim('/') ?? "";
                string cleanHost = uri.Host.Replace("www.", "").Split('.')[0];
                string rawName = !string.IsNullOrWhiteSpace(lastSegment) && lastSegment.Length > 2
                    ? Path.GetFileNameWithoutExtension(lastSegment)
                    : $"{cleanHost}_loadstring";

                string safeName = SanitizeFileName(rawName);
                if (!string.IsNullOrWhiteSpace(safeName))
                    return $"{safeName}.lua";
            }

            string tabClean = SanitizeFileName(activeTabBtn.Text.Replace("   x", "").Trim());
            return string.IsNullOrWhiteSpace(tabClean) ? "AutoSaved_Script.lua" : $"{tabClean}.lua";
        }

        private static string SanitizeFileName(string name)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                name = name.Replace(c, '_');
            }
            return name.Replace(' ', '_');
        }

        private void AttachEditorFeatures(RichTextBox editor)
        {
            editor.KeyPress += (s, e) =>
            {
                char openChar = e.KeyChar;
                char closeChar = openChar switch
                {
                    '(' => ')',
                    '"' => '"',
                    '\'' => '\'',
                    '[' => ']',
                    '{' => '}',
                    _ => '\0'
                };

                int pos = editor.SelectionStart;

                if ((openChar == ')' || openChar == '"' || openChar == '\'' || openChar == ']' || openChar == '}')
                    && pos < editor.Text.Length && editor.Text[pos] == openChar)
                {
                    e.Handled = true;
                    editor.SelectionStart = pos + 1;
                    return;
                }

                if (closeChar != '\0')
                {
                    e.Handled = true;
                    string selectedText = editor.SelectedText;
                    editor.SelectedText = $"{openChar}{selectedText}{closeChar}";
                    editor.SelectionStart = pos + 1 + selectedText.Length;
                }
            };

            editor.KeyDown += (s, e) =>
            {
                if ((e.Control && e.KeyCode == Keys.V) || (e.Shift && e.KeyCode == Keys.Insert))
                {
                    autoSaveTimer.Stop();
                    autoSaveTimer.Start();
                }

                if (e.KeyCode == Keys.Back && editor.SelectionLength == 0)
                {
                    int pos = editor.SelectionStart;
                    if (pos > 0 && pos < editor.Text.Length)
                    {
                        char prev = editor.Text[pos - 1];
                        char next = editor.Text[pos];
                        bool isPair = (prev == '(' && next == ')') ||
                                      (prev == '"' && next == '"') ||
                                      (prev == '\'' && next == '\'') ||
                                      (prev == '[' && next == ']') ||
                                      (prev == '{' && next == '}');

                        if (isPair)
                        {
                            e.SuppressKeyPress = true;
                            editor.Select(pos - 1, 2);
                            editor.SelectedText = "";
                            editor.SelectionStart = pos - 1;
                        }
                    }
                }
            };

            editor.TextChanged += (s, e) =>
            {
                if (!isHighlighting)
                {
                    HighlightLua(editor);
                }

                autoSaveTimer.Stop();
                autoSaveTimer.Start();
            };
        }

        private void HighlightLua(RichTextBox rtb)
        {
            if (isHighlighting) return;
            isHighlighting = true;

            int selStart = rtb.SelectionStart;
            int selLen = rtb.SelectionLength;

            rtb.SelectAll();
            rtb.SelectionColor = Color.FromArgb(220, 225, 240);

            ApplyRegexColor(rtb, "\\b(and|break|do|else|elseif|end|false|for|function|goto|if|in|local|nil|not|or|repeat|return|then|true|until|while|task|spawn|wait)\\b", Color.FromArgb(198, 120, 221));
            ApplyRegexColor(rtb, "\\b(game|workspace|script|print|warn|error|pairs|ipairs|next|select|type|typeof|tonumber|tostring|pcall|xpcall|getgenv|getrenv|loadstring|hookfunction|hookmetamethod|newcclosure|readfile|writefile|identifyexecutor|setclipboard|Instance|Vector3|CFrame|Color3|UDim2|Enum)\\b", Color.FromArgb(97, 175, 239));
            ApplyRegexColor(rtb, "\\b\\d+(\\.\\d+)?\\b", Color.FromArgb(209, 154, 102));
            ApplyRegexColor(rtb, "\"[^\"]*\"|'[^']*'", Color.FromArgb(152, 195, 121));
            ApplyRegexColor(rtb, "--[^\\r\\n]*", Color.FromArgb(110, 118, 135));

            rtb.SelectionStart = selStart;
            rtb.SelectionLength = selLen;
            rtb.SelectionColor = Color.FromArgb(220, 225, 240);

            isHighlighting = false;
        }

        private static void ApplyRegexColor(RichTextBox rtb, string pattern, Color color)
        {
            foreach (Match m in Regex.Matches(rtb.Text, pattern))
            {
                rtb.Select(m.Index, m.Length);
                rtb.SelectionColor = color;
            }
        }

        private void ApplyRoundedCorners()
        {
            Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 14, 14));
            Resize += (s, e) => Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 14, 14));

            Button[] roundedButtons = { btnExecute, btnClear, btnOpen, btnSave, btnAddTab, btnAttach, btnTabScript1, btnTabClients, btnRefreshClients };
            foreach (var btn in roundedButtons)
            {
                RoundControl(btn, 8);
            }
            RoundControl(richTextBox1, 8);
            RoundControl(clientsPanel, 8);
            RoundControl(flowClients, 8);
        }

        private void RoundControl(Control ctrl, int radius)
        {
            ctrl.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, ctrl.Width, ctrl.Height, radius, radius));
            ctrl.Resize += (s, e) => ctrl.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, ctrl.Width, ctrl.Height, radius, radius));
        }

        private void topBar_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, 0x2, 0);
            }
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            AutoSaveCurrentScript();
            SaveLastSession();
            Environment.Exit(0);
        }

        private void btnMin_Click(object? sender, EventArgs e) => WindowState = FormWindowState.Minimized;

        private void btnTabScript1_Click(object? sender, EventArgs e) => SwitchToScriptTab(btnTabScript1);

        private async void btnTabClients_Click(object? sender, EventArgs e)
        {
            foreach (var pair in tabEditors)
            {
                pair.Key.BackColor = Color.FromArgb(20, 20, 26);
                pair.Key.ForeColor = Color.FromArgb(160, 160, 175);
                pair.Value.Visible = false;
            }
            btnTabClients.BackColor = Color.FromArgb(32, 32, 42);
            btnTabClients.ForeColor = Color.White;
            clientsPanel.Visible = true;
            await RefreshClientsAsync();
        }

        private void SwitchToScriptTab(Button tabBtn)
        {
            clientsPanel.Visible = false;
            btnTabClients.BackColor = Color.FromArgb(20, 20, 26);
            btnTabClients.ForeColor = Color.FromArgb(160, 160, 175);

            foreach (var pair in tabEditors)
            {
                pair.Key.BackColor = Color.FromArgb(20, 20, 26);
                pair.Key.ForeColor = Color.FromArgb(160, 160, 175);
                pair.Value.Visible = false;
            }

            activeTabBtn = tabBtn;
            activeEditor = tabEditors[tabBtn];
            activeTabBtn.BackColor = Color.FromArgb(32, 32, 42);
            activeTabBtn.ForeColor = Color.White;
            activeEditor.Visible = true;
            activeEditor.Focus();
            SaveLastSession();
        }

        private void RepositionExtraTabs()
        {
            int index = 0;
            foreach (var tabBtn in tabEditors.Keys)
            {
                if (tabBtn == btnTabScript1) continue;
                int xOffset = 208 + (index * 108);
                tabBtn.Location = new Point(xOffset, 4);
                index++;
            }
        }

        private void btnAddTab_Click(object? sender, EventArgs e)
        {
            scriptCount++;

            Button newTabBtn = new()
            {
                BackColor = Color.FromArgb(20, 20, 26),
                FlatStyle = FlatStyle.Flat,
                Font = new System.Drawing.Font("Segoe UI Semibold", 9F),
                ForeColor = Color.FromArgb(160, 160, 175),
                Size = new Size(102, 28),
                Text = $"Script {scriptCount}   x",
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0),
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand
            };
            newTabBtn.FlatAppearance.BorderSize = 0;
            RoundControl(newTabBtn, 8);

            RichTextBox newEditor = new()
            {
                BackColor = Color.FromArgb(20, 20, 26),
                BorderStyle = BorderStyle.None,
                Dock = DockStyle.Fill,
                Font = new System.Drawing.Font("Consolas", 11F),
                ForeColor = Color.FromArgb(220, 225, 240),
                Visible = false
            };
            RoundControl(newEditor, 8);
            AttachEditorFeatures(newEditor);

            newTabBtn.MouseUp += (s, args) =>
            {
                if (args.X >= newTabBtn.Width - 26)
                {
                    editorHost.Controls.Remove(newEditor);
                    tabBar.Controls.Remove(newTabBtn);
                    tabEditors.Remove(newTabBtn);
                    newEditor.Dispose();
                    newTabBtn.Dispose();

                    RepositionExtraTabs();

                    if (activeTabBtn == newTabBtn && !clientsPanel.Visible)
                    {
                        SwitchToScriptTab(tabEditors.Keys.Last());
                    }
                }
                else
                {
                    SwitchToScriptTab(newTabBtn);
                }
            };

            tabEditors[newTabBtn] = newEditor;
            tabBar.Controls.Add(newTabBtn);
            editorHost.Controls.Add(newEditor);

            RepositionExtraTabs();
            SwitchToScriptTab(newTabBtn);
        }

        private async void btnAttach_Click(object? sender, EventArgs e)
        {
            api?.AttachAPI();
            lblStatus.Text = "Injecting...";
            lblStatus.ForeColor = Color.FromArgb(235, 180, 60);

            await Task.Delay(1600);
            InjectEnvAndAccountReader();
            isInjected = true;

            await Task.Delay(700);
            await RefreshClientsAsync();

            lblStatus.Text = "Injected";
            lblStatus.ForeColor = Color.FromArgb(70, 205, 125);
        }

        private void btnExecute_Click(object? sender, EventArgs e)
        {
            if (clientsPanel.Visible)
            {
                MessageBox.Show("Switch to a Script tab first.", "MazloExecutor");
                return;
            }
            AutoSaveCurrentScript();
            SaveLastSession();
            api?.ExecuteScript(activeEditor.Text);
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            if (!clientsPanel.Visible)
            {
                activeEditor.Clear();
                SaveLastSession();
            }
        }

        private void btnOpen_Click(object? sender, EventArgs e)
        {
            if (clientsPanel.Visible) return;
            EnsureFolders();
            using OpenFileDialog ofd = new()
            {
                InitialDirectory = ScriptsDir,
                Filter = "Lua/Text Files (*.lua;*.txt)|*.lua;*.txt|All Files (*.*)|*.*"
            };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                activeEditor.Text = File.ReadAllText(ofd.FileName);
                SaveLastSession();
            }
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (clientsPanel.Visible) return;
            EnsureFolders();
            using SaveFileDialog sfd = new()
            {
                InitialDirectory = ScriptsDir,
                Filter = "Lua Script (*.lua)|*.lua|Text File (*.txt)|*.txt"
            };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sfd.FileName, activeEditor.Text);
                SaveLastSession();
            }
        }

        private async void btnRefreshClients_Click(object? sender, EventArgs e)
        {
            InjectEnvAndAccountReader();
            await Task.Delay(500);
            await RefreshClientsAsync();
        }

        private void InjectEnvAndAccountReader()
        {
            string initScript =
                "local env = (getgenv and getgenv()) or _G\n" +
                "env.identifyexecutor = function() return 'MazloExecutor', '1.0.0' end\n" +
                "env.getexecutorname = env.identifyexecutor\n" +
                "local debugFuncs = { 'getupvalue', 'getupvalues', 'setupvalue', 'getconstant', 'getconstants', 'setconstant', 'getinfo', 'getproto', 'getprotos', 'getstack', 'setstack' }\n" +
                "for _, name in ipairs(debugFuncs) do\n" +
                "    if type(debug[name]) == 'function' and type(env[name]) ~= 'function' then\n" +
                "        env[name] = debug[name]\n" +
                "    elseif type(env[name]) == 'function' and type(debug[name]) ~= 'function' then\n" +
                "        debug[name] = env[name]\n" +
                "    end\n" +
                "end\n" +
                "env.toclipboard = env.toclipboard or env.setclipboard\n" +
                "env.cloneref = env.cloneref or function(inst) return inst end\n" +
                "env.gethui = env.gethui or function() return game:GetService('CoreGui') end\n" +
                "-- Built-in Anti-AFK (prevents 20-minute idle disconnect)\n" +
                "if not env._IMRANE_ANTIAFK then\n" +
                "    env._IMRANE_ANTIAFK = true\n" +
                "    task.spawn(function()\n" +
                "        local Players = game:GetService('Players')\n" +
                "        local VirtualUser = game:GetService('VirtualUser')\n" +
                "        local lp = Players.LocalPlayer or Players.PlayerAdded:Wait()\n" +
                "        lp.Idled:Connect(function()\n" +
                "            VirtualUser:CaptureController()\n" +
                "            VirtualUser:ClickButton2(Vector2.new())\n" +
                "        end)\n" +
                "    end)\n" +
                "end\n" +
                "task.spawn(function()\n" +
                "    local Players = game:GetService('Players')\n" +
                "    local lp = Players.LocalPlayer\n" +
                "    local tries = 0\n" +
                "    while not lp and tries < 30 do\n" +
                "        task.wait(0.2)\n" +
                "        lp = Players.LocalPlayer\n" +
                "        tries = tries + 1\n" +
                "    end\n" +
                "    if lp then\n" +
                "        local info = lp.Name .. '|' .. lp.DisplayName .. '|' .. tostring(lp.UserId) .. '|' .. tostring(game.PlaceId)\n" +
                "        if writefile then pcall(writefile, 'imrane_latest_account.txt', info) end\n" +
                "        warn('[IMRANE_PROFILE]' .. info)\n" +
                "    end\n" +
                "end)";
            api?.ExecuteScript(initScript);
        }

        private async Task<(string Username, string DisplayName, string UserId, string PlaceId)> GetAccountMetadataAsync(Process proc)
        {
            string username = "";
            string displayName = "";
            string userId = "0";
            string placeId = "N/A";

            string[] searchRoots =
            {
                AppDomain.CurrentDomain.BaseDirectory,
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
            };

            foreach (string root in searchRoots)
            {
                try
                {
                    if (!Directory.Exists(root)) continue;
                    string? foundFile = Directory.EnumerateFiles(root, "imrane_latest_account.txt", SearchOption.AllDirectories)
                        .OrderByDescending(File.GetLastWriteTimeUtc)
                        .FirstOrDefault();

                    if (foundFile != null)
                    {
                        string[] parts = File.ReadAllText(foundFile).Trim().Split('|');
                        if (parts.Length >= 3 && parts[2] != "0")
                        {
                            username = parts[0];
                            displayName = parts[1];
                            userId = parts[2];
                            placeId = parts.Length >= 4 ? parts[3] : "N/A";
                            break;
                        }
                    }
                }
                catch { }
            }

            if (userId == "0" || string.IsNullOrEmpty(username))
            {
                try
                {
                    string logsDir = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "Roblox", "logs");

                    if (Directory.Exists(logsDir))
                    {
                        var recentLogs = new DirectoryInfo(logsDir)
                            .GetFiles("*_Player_*.log")
                            .OrderByDescending(f => f.LastWriteTimeUtc)
                            .Take(3);

                        foreach (var logFile in recentLogs)
                        {
                            using var fs = new FileStream(logFile.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                            using var sr = new StreamReader(fs);
                            string content = sr.ReadToEnd();

                            Match tagMatch = Regex.Match(content, @"\[IMRANE_PROFILE\]([^|\r\n]+)\|([^|\r\n]+)\|(\d+)\|(\d+)");
                            if (tagMatch.Success)
                            {
                                username = tagMatch.Groups[1].Value;
                                displayName = tagMatch.Groups[2].Value;
                                userId = tagMatch.Groups[3].Value;
                                placeId = tagMatch.Groups[4].Value;
                                break;
                            }

                            string logUserId = Regex.Match(content, @"""UserId""\s*:\s*(\d+)|UserId[:=]\s*(\d+)|userid=(\d+)", RegexOptions.IgnoreCase)
                                .Groups.Cast<Group>().Skip(1).FirstOrDefault(g => g.Success && g.Value != "0")?.Value ?? "0";

                            string logUserName = Regex.Match(content, @"""UserName""\s*:\s*""([^""]+)""|UserName[:=]\s*([A-Za-z0-9_]+)", RegexOptions.IgnoreCase)
                                .Groups.Cast<Group>().Skip(1).FirstOrDefault(g => g.Success)?.Value ?? "";

                            string logPlaceId = Regex.Match(content, @"""PlaceId""\s*:\s*(\d+)|Place ID[:=]\s*(\d+)|placeId=(\d+)", RegexOptions.IgnoreCase)
                                .Groups.Cast<Group>().Skip(1).FirstOrDefault(g => g.Success && g.Value != "0")?.Value ?? "N/A";

                            if (logUserId != "0" || !string.IsNullOrEmpty(logUserName))
                            {
                                userId = logUserId;
                                username = logUserName;
                                placeId = logPlaceId;
                                break;
                            }
                        }
                    }
                }
                catch { }
            }

            if (userId != "0" && (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(displayName)))
            {
                try
                {
                    string userJson = await _http.GetStringAsync($"https://users.roblox.com/v1/users/{userId}");
                    using JsonDocument doc = JsonDocument.Parse(userJson);
                    if (string.IsNullOrEmpty(username))
                        username = doc.RootElement.GetProperty("name").GetString() ?? $"User_{userId}";
                    if (string.IsNullOrEmpty(displayName))
                        displayName = doc.RootElement.GetProperty("displayName").GetString() ?? username;
                }
                catch { }
            }

            if (string.IsNullOrEmpty(username)) username = "RobloxPlayer";
            if (string.IsNullOrEmpty(displayName)) displayName = username;

            return (username, displayName, userId, placeId);
        }

        private async Task RefreshClientsAsync()
        {
            flowClients.SuspendLayout();
            flowClients.Controls.Clear();

            Process[] procs = Process.GetProcessesByName("RobloxPlayerBeta");

            if (procs.Length == 0)
            {
                isInjected = false;
                lblStatus.Text = "Not Injected";
                lblStatus.ForeColor = Color.FromArgb(220, 75, 85);

                flowClients.Controls.Add(new Label
                {
                    Text = "No Roblox clients are currently open.",
                    ForeColor = Color.FromArgb(160, 160, 175),
                    Font = new System.Drawing.Font("Segoe UI", 9.5F),
                    AutoSize = true,
                    Padding = new Padding(8, 12, 8, 8)
                });
                flowClients.ResumeLayout();
                return;
            }

            foreach (Process p in procs)
            {
                var info = await GetAccountMetadataAsync(p);
                Panel card = BuildClientCard(p.Id, info.DisplayName, info.Username, info.UserId, info.PlaceId, isInjected);
                flowClients.Controls.Add(card);
            }

            flowClients.ResumeLayout();
        }

        private Panel BuildClientCard(int pid, string displayName, string username, string userId, string placeId, bool attached)
        {
            Panel card = new()
            {
                Width = Math.Max(700, flowClients.ClientSize.Width - 22),
                Height = 76,
                BackColor = Color.FromArgb(24, 24, 32),
                Margin = new Padding(2, 4, 2, 6)
            };
            RoundControl(card, 8);

            PictureBox avatarBox = new()
            {
                Width = 54,
                Height = 54,
                Location = new Point(11, 11),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(34, 34, 44)
            };
            RoundControl(avatarBox, 27);

            if (userId != "0")
            {
                _ = LoadAvatarAsync(avatarBox, userId);
            }

            Label lblUser = new()
            {
                Text = $"{displayName}  (@{username})",
                ForeColor = Color.FromArgb(235, 235, 240),
                Font = new System.Drawing.Font("Segoe UI Semibold", 10F),
                Location = new Point(76, 13),
                AutoSize = true
            };

            Label lblMeta = new()
            {
                Text = $"PID: {pid}   |   UserID: {userId}   |   PlaceID: {placeId}",
                ForeColor = Color.FromArgb(160, 160, 175),
                Font = new System.Drawing.Font("Segoe UI", 8.5F),
                Location = new Point(76, 39),
                AutoSize = true
            };

            Label lblBadge = new()
            {
                Text = attached ? "Injected" : "Not Injected",
                ForeColor = attached ? Color.FromArgb(70, 205, 125) : Color.FromArgb(220, 75, 85),
                Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F),
                Location = new Point(card.Width - 95, 29),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                AutoSize = true
            };

            card.Controls.Add(avatarBox);
            card.Controls.Add(lblUser);
            card.Controls.Add(lblMeta);
            card.Controls.Add(lblBadge);

            return card;
        }

        private async Task LoadAvatarAsync(PictureBox target, string userId)
        {
            try
            {
                string apiUrl = $"https://thumbnails.roblox.com/v1/users/avatar-headshot?userIds={userId}&size=150x150&format=Png&isCircular=true";
                string json = await _http.GetStringAsync(apiUrl);

                using JsonDocument doc = JsonDocument.Parse(json);
                string? imageUrl = doc.RootElement.GetProperty("data")[0].GetProperty("imageUrl").GetString();

                if (!string.IsNullOrEmpty(imageUrl))
                {
                    byte[] imgBytes = await _http.GetByteArrayAsync(imageUrl);
                    using var ms = new MemoryStream(imgBytes);
                    target.Image = Image.FromStream(ms);
                }
            }
            catch { }
        }
    }
}
