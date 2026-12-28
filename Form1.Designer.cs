#nullable enable
namespace MazloExecutor
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        public System.Windows.Forms.Panel topBar;
        public System.Windows.Forms.Label lblTitle;
        public System.Windows.Forms.Label lblStatus;
        public System.Windows.Forms.Button btnClose;
        public System.Windows.Forms.Button btnMin;
        public System.Windows.Forms.Panel bottomBar;
        public System.Windows.Forms.Button btnExecute;
        public System.Windows.Forms.Button btnClear;
        public System.Windows.Forms.Button btnOpen;
        public System.Windows.Forms.Button btnSave;
        public System.Windows.Forms.Button btnAttach;
        public System.Windows.Forms.Button btnAddTab;
        public System.Windows.Forms.Panel tabBar;
        public System.Windows.Forms.Button btnTabScript1;
        public System.Windows.Forms.Button btnTabClients;
        public System.Windows.Forms.Panel editorHost;
        public System.Windows.Forms.RichTextBox richTextBox1;
        public System.Windows.Forms.Panel clientsPanel;
        public System.Windows.Forms.ListBox listClients;
        public System.Windows.Forms.Button btnRefreshClients;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            topBar = new Panel();
            lblTitle = new Label();
            lblStatus = new Label();
            btnMin = new Button();
            btnClose = new Button();
            tabBar = new Panel();
            btnTabScript1 = new Button();
            btnTabClients = new Button();
            bottomBar = new Panel();
            btnExecute = new Button();
            btnClear = new Button();
            btnOpen = new Button();
            btnSave = new Button();
            btnAddTab = new Button();
            btnAttach = new Button();
            editorHost = new Panel();
            richTextBox1 = new RichTextBox();
            clientsPanel = new Panel();
            btnRefreshClients = new Button();
            listClients = new ListBox();
            topBar.SuspendLayout();
            tabBar.SuspendLayout();
            bottomBar.SuspendLayout();
            editorHost.SuspendLayout();
            clientsPanel.SuspendLayout();
            SuspendLayout();

            // topBar
            topBar.BackColor = Color.FromArgb(14, 14, 18);
            topBar.Controls.Add(lblStatus);
            topBar.Controls.Add(lblTitle);
            topBar.Controls.Add(btnMin);
            topBar.Controls.Add(btnClose);
            topBar.Dock = DockStyle.Top;
            topBar.Location = new Point(0, 0);
            topBar.Name = "topBar";
            topBar.Size = new Size(800, 38);
            topBar.TabIndex = 0;
            topBar.MouseDown += topBar_MouseDown;

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            lblTitle.ForeColor = Color.FromArgb(235, 235, 240);
            lblTitle.Location = new Point(14, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(106, 19);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "MazloExecutor";

            // lblStatus
            lblStatus.AutoSize = true;
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            lblStatus.ForeColor = Color.FromArgb(220, 75, 85);
            lblStatus.Location = new Point(132, 12);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(80, 15);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Not Injected";

            // btnMin
            btnMin.BackColor = Color.FromArgb(14, 14, 18);
            btnMin.Dock = DockStyle.Right;
            btnMin.FlatAppearance.BorderSize = 0;
            btnMin.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 30, 38);
            btnMin.FlatStyle = FlatStyle.Flat;
            btnMin.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            btnMin.ForeColor = Color.FromArgb(150, 150, 165);
            btnMin.Location = new Point(716, 0);
            btnMin.Name = "btnMin";
            btnMin.Size = new Size(42, 38);
            btnMin.TabIndex = 2;
            btnMin.Text = "-";
            btnMin.UseVisualStyleBackColor = false;
            btnMin.Click += btnMin_Click;

            // btnClose
            btnClose.BackColor = Color.FromArgb(14, 14, 18);
            btnClose.Dock = DockStyle.Right;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(190, 45, 55);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            btnClose.ForeColor = Color.FromArgb(150, 150, 165);
            btnClose.Location = new Point(758, 0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(42, 38);
            btnClose.TabIndex = 3;
            btnClose.Text = "X";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;

            // tabBar
            tabBar.BackColor = Color.FromArgb(14, 14, 18);
            tabBar.Controls.Add(btnTabClients);
            tabBar.Controls.Add(btnTabScript1);
            tabBar.Dock = DockStyle.Top;
            tabBar.Location = new Point(0, 38);
            tabBar.Name = "tabBar";
            tabBar.Padding = new Padding(12, 4, 12, 4);
            tabBar.Size = new Size(800, 36);
            tabBar.TabIndex = 1;

            // btnTabScript1
            btnTabScript1.BackColor = Color.FromArgb(32, 32, 42);
            btnTabScript1.FlatAppearance.BorderSize = 0;
            btnTabScript1.FlatStyle = FlatStyle.Flat;
            btnTabScript1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            btnTabScript1.ForeColor = Color.White;
            btnTabScript1.Location = new Point(12, 4);
            btnTabScript1.Name = "btnTabScript1";
            btnTabScript1.Size = new Size(92, 28);
            btnTabScript1.TabIndex = 0;
            btnTabScript1.Text = "Script 1";
            btnTabScript1.UseVisualStyleBackColor = false;
            btnTabScript1.Click += btnTabScript1_Click;

            // btnTabClients
            btnTabClients.BackColor = Color.FromArgb(20, 20, 26);
            btnTabClients.FlatAppearance.BorderSize = 0;
            btnTabClients.FlatStyle = FlatStyle.Flat;
            btnTabClients.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            btnTabClients.ForeColor = Color.FromArgb(160, 160, 175);
            btnTabClients.Location = new Point(110, 4);
            btnTabClients.Name = "btnTabClients";
            btnTabClients.Size = new Size(92, 28);
            btnTabClients.TabIndex = 1;
            btnTabClients.Text = "Clients";
            btnTabClients.UseVisualStyleBackColor = false;
            btnTabClients.Click += btnTabClients_Click;

            // bottomBar
            bottomBar.BackColor = Color.FromArgb(14, 14, 18);
            bottomBar.Controls.Add(btnAttach);
            bottomBar.Controls.Add(btnAddTab);
            bottomBar.Controls.Add(btnSave);
            bottomBar.Controls.Add(btnOpen);
            bottomBar.Controls.Add(btnClear);
            bottomBar.Controls.Add(btnExecute);
            bottomBar.Dock = DockStyle.Bottom;
            bottomBar.Location = new Point(0, 408);
            bottomBar.Name = "bottomBar";
            bottomBar.Size = new Size(800, 52);
            bottomBar.TabIndex = 2;

            // btnExecute
            btnExecute.BackColor = Color.FromArgb(95, 75, 195);
            btnExecute.FlatAppearance.BorderSize = 0;
            btnExecute.FlatStyle = FlatStyle.Flat;
            btnExecute.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            btnExecute.ForeColor = Color.White;
            btnExecute.Location = new Point(12, 10);
            btnExecute.Name = "btnExecute";
            btnExecute.Size = new Size(92, 32);
            btnExecute.TabIndex = 0;
            btnExecute.Text = "Execute";
            btnExecute.UseVisualStyleBackColor = false;
            btnExecute.Click += btnExecute_Click;

            // btnClear
            btnClear.BackColor = Color.FromArgb(24, 24, 32);
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            btnClear.ForeColor = Color.FromArgb(225, 225, 235);
            btnClear.Location = new Point(112, 10);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(76, 32);
            btnClear.TabIndex = 1;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;

            // btnOpen
            btnOpen.BackColor = Color.FromArgb(24, 24, 32);
            btnOpen.FlatAppearance.BorderSize = 0;
            btnOpen.FlatStyle = FlatStyle.Flat;
            btnOpen.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            btnOpen.ForeColor = Color.FromArgb(225, 225, 235);
            btnOpen.Location = new Point(196, 10);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(76, 32);
            btnOpen.TabIndex = 2;
            btnOpen.Text = "Open";
            btnOpen.UseVisualStyleBackColor = false;
            btnOpen.Click += btnOpen_Click;

            // btnSave
            btnSave.BackColor = Color.FromArgb(24, 24, 32);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            btnSave.ForeColor = Color.FromArgb(225, 225, 235);
            btnSave.Location = new Point(280, 10);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(76, 32);
            btnSave.TabIndex = 3;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;

            // btnAddTab
            btnAddTab.BackColor = Color.FromArgb(24, 24, 32);
            btnAddTab.FlatAppearance.BorderSize = 0;
            btnAddTab.FlatStyle = FlatStyle.Flat;
            btnAddTab.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            btnAddTab.ForeColor = Color.FromArgb(225, 225, 235);
            btnAddTab.Location = new Point(364, 10);
            btnAddTab.Name = "btnAddTab";
            btnAddTab.Size = new Size(76, 32);
            btnAddTab.TabIndex = 4;
            btnAddTab.Text = "+ Tab";
            btnAddTab.UseVisualStyleBackColor = false;
            btnAddTab.Click += btnAddTab_Click;

            // btnAttach
            btnAttach.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAttach.BackColor = Color.FromArgb(34, 130, 88);
            btnAttach.FlatAppearance.BorderSize = 0;
            btnAttach.FlatStyle = FlatStyle.Flat;
            btnAttach.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            btnAttach.ForeColor = Color.White;
            btnAttach.Location = new Point(696, 10);
            btnAttach.Name = "btnAttach";
            btnAttach.Size = new Size(92, 32);
            btnAttach.TabIndex = 5;
            btnAttach.Text = "Attach";
            btnAttach.UseVisualStyleBackColor = false;
            btnAttach.Click += btnAttach_Click;

            // editorHost
            editorHost.BackColor = Color.FromArgb(14, 14, 18);
            editorHost.Controls.Add(clientsPanel);
            editorHost.Controls.Add(richTextBox1);
            editorHost.Dock = DockStyle.Fill;
            editorHost.Location = new Point(0, 74);
            editorHost.Name = "editorHost";
            editorHost.Padding = new Padding(12, 4, 12, 4);
            editorHost.Size = new Size(800, 334);
            editorHost.TabIndex = 3;

            // richTextBox1
            richTextBox1.BackColor = Color.FromArgb(20, 20, 26);
            richTextBox1.BorderStyle = BorderStyle.None;
            richTextBox1.Dock = DockStyle.Fill;
            richTextBox1.Font = new System.Drawing.Font("Consolas", 11F);
            richTextBox1.ForeColor = Color.FromArgb(220, 225, 240);
            richTextBox1.Location = new Point(12, 4);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(776, 326);
            richTextBox1.TabIndex = 0;
            richTextBox1.Text = "print(\"hi\")";

            // clientsPanel
            clientsPanel.BackColor = Color.FromArgb(20, 20, 26);
            clientsPanel.Controls.Add(listClients);
            clientsPanel.Controls.Add(btnRefreshClients);
            clientsPanel.Dock = DockStyle.Fill;
            clientsPanel.Location = new Point(12, 4);
            clientsPanel.Name = "clientsPanel";
            clientsPanel.Padding = new Padding(10);
            clientsPanel.Size = new Size(776, 326);
            clientsPanel.TabIndex = 1;
            clientsPanel.Visible = false;

            // btnRefreshClients
            btnRefreshClients.BackColor = Color.FromArgb(95, 75, 195);
            btnRefreshClients.Dock = DockStyle.Top;
            btnRefreshClients.FlatAppearance.BorderSize = 0;
            btnRefreshClients.FlatStyle = FlatStyle.Flat;
            btnRefreshClients.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            btnRefreshClients.ForeColor = Color.White;
            btnRefreshClients.Location = new Point(10, 10);
            btnRefreshClients.Name = "btnRefreshClients";
            btnRefreshClients.Size = new Size(756, 32);
            btnRefreshClients.TabIndex = 0;
            btnRefreshClients.Text = "Refresh Connected Accounts";
            btnRefreshClients.UseVisualStyleBackColor = false;
            btnRefreshClients.Click += btnRefreshClients_Click;

            // listClients
            listClients.BackColor = Color.FromArgb(14, 14, 18);
            listClients.BorderStyle = BorderStyle.None;
            listClients.Dock = DockStyle.Fill;
            listClients.Font = new System.Drawing.Font("Segoe UI", 10F);
            listClients.ForeColor = Color.FromArgb(235, 235, 240);
            listClients.FormattingEnabled = true;
            listClients.ItemHeight = 24;
            listClients.Location = new Point(10, 42);
            listClients.Name = "listClients";
            listClients.Size = new Size(756, 274);
            listClients.TabIndex = 1;

            // Form1
            BackColor = Color.FromArgb(14, 14, 18);
            ClientSize = new Size(800, 460);
            Controls.Add(editorHost);
            Controls.Add(bottomBar);
            Controls.Add(tabBar);
            Controls.Add(topBar);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MazloExecutor";
            topBar.ResumeLayout(false);
            topBar.PerformLayout();
            tabBar.ResumeLayout(false);
            bottomBar.ResumeLayout(false);
            editorHost.ResumeLayout(false);
            clientsPanel.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
