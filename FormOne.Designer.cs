namespace ChessTournamentPairing2
{
    partial class FormOne
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormOne));
            lstPairings = new ListBox();
            dgvPlayers = new DataGridView();
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            pbStatus = new ToolStripProgressBar();
            openToolStripButton = new ToolStripButton();
            saveToolStripButton = new ToolStripButton();
            printToolStripButton = new ToolStripButton();
            toolStripSeparator = new ToolStripSeparator();
            copyToolStripButton = new ToolStripButton();
            pasteToolStripButton = new ToolStripButton();
            tsBtnLoad = new ToolStripButton();
            tsDropSheets = new ToolStripDropDownButton();
            toolStripComboBox1 = new ToolStripComboBox();
            toolStripSeparator1 = new ToolStripSeparator();
            tsDropSystem = new ToolStripDropDownButton();
            menuSwiss = new ToolStripMenuItem();
            menuRoundRobin = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            tsSplitParings = new ToolStripSplitButton();
            menuRound1 = new ToolStripMenuItem();
            menuRoundNext = new ToolStripMenuItem();
            tsDropActions = new ToolStripDropDownButton();
            menuOpenFolder = new ToolStripMenuItem();
            toolStripSeparator5 = new ToolStripSeparator();
            menuExport = new ToolStripMenuItem();
            menuReset = new ToolStripMenuItem();
            menuStripSeparator3 = new ToolStripSeparator();
            menuBack = new ToolStripMenuItem();
            toolStripSeparator6 = new ToolStripSeparator();
            menuImportLocal = new ToolStripMenuItem();
            menuUploadToGoogle = new ToolStripMenuItem();
            toolStripSeparator7 = new ToolStripSeparator();
            toolStripSeparator3 = new ToolStripSeparator();
            clipToolStripButton = new ToolStripButton();
            toolStripSeparator4 = new ToolStripSeparator();
            helpToolStripButton = new ToolStripButton();
            toolStrip1 = new ToolStrip();
            tsTxtSearch = new ToolStripTextBox();
            openPairingsDialog = new OpenFileDialog();
            printParingsDialog = new PrintDialog();
            printPairingsDoc = new System.Drawing.Printing.PrintDocument();
            ((System.ComponentModel.ISupportInitialize)dgvPlayers).BeginInit();
            statusStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lstPairings
            // 
            lstPairings.FormattingEnabled = true;
            lstPairings.Location = new Point(1280, 89);
            lstPairings.Name = "lstPairings";
            lstPairings.Size = new Size(798, 1188);
            lstPairings.TabIndex = 3;
            // 
            // dgvPlayers
            // 
            dgvPlayers.AllowUserToOrderColumns = true;
            dgvPlayers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPlayers.Location = new Point(12, 89);
            dgvPlayers.Name = "dgvPlayers";
            dgvPlayers.RowHeadersWidth = 82;
            dgvPlayers.Size = new Size(1240, 1182);
            dgvPlayers.TabIndex = 4;
            // 
            // statusStrip1
            // 
            statusStrip1.AccessibleRole = AccessibleRole.Alert;
            statusStrip1.AutoSize = false;
            statusStrip1.BackColor = Color.Bisque;
            statusStrip1.ImageScalingSize = new Size(32, 32);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus, pbStatus });
            statusStrip1.Location = new Point(0, 1289);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.RenderMode = ToolStripRenderMode.ManagerRenderMode;
            statusStrip1.Size = new Size(2127, 61);
            statusStrip1.TabIndex = 13;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = false;
            lblStatus.BackColor = SystemColors.ControlLightLight;
            lblStatus.DisplayStyle = ToolStripItemDisplayStyle.Text;
            lblStatus.Font = new Font("Segoe UI", 11F);
            lblStatus.Name = "lblStatus";
            lblStatus.Padding = new Padding(0, 0, 15, 0);
            lblStatus.Size = new Size(1280, 51);
            lblStatus.Text = "lblStatus";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblStatus.TextDirection = ToolStripTextDirection.Horizontal;
            // 
            // pbStatus
            // 
            pbStatus.AutoSize = false;
            pbStatus.Name = "pbStatus";
            pbStatus.RightToLeftLayout = true;
            pbStatus.Size = new Size(570, 49);
            // 
            // openToolStripButton
            // 
            openToolStripButton.BackColor = SystemColors.ControlLightLight;
            openToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            openToolStripButton.Image = (Image)resources.GetObject("openToolStripButton.Image");
            openToolStripButton.ImageTransparentColor = Color.Magenta;
            openToolStripButton.Name = "openToolStripButton";
            openToolStripButton.Size = new Size(46, 36);
            openToolStripButton.Text = "&Открыть сохраненный файл жеребьевки (TXT / CSV";
            openToolStripButton.Click += openToolStripButton_Click;
            // 
            // saveToolStripButton
            // 
            saveToolStripButton.BackColor = SystemColors.ControlLightLight;
            saveToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            saveToolStripButton.Image = (Image)resources.GetObject("saveToolStripButton.Image");
            saveToolStripButton.ImageTransparentColor = Color.Magenta;
            saveToolStripButton.Name = "saveToolStripButton";
            saveToolStripButton.Size = new Size(46, 36);
            saveToolStripButton.Text = "&Сохранить";
            saveToolStripButton.Click += btnExportPairings_Click;
            // 
            // printToolStripButton
            // 
            printToolStripButton.BackColor = SystemColors.ControlLightLight;
            printToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            printToolStripButton.Image = (Image)resources.GetObject("printToolStripButton.Image");
            printToolStripButton.ImageTransparentColor = Color.Magenta;
            printToolStripButton.Name = "printToolStripButton";
            printToolStripButton.Size = new Size(46, 36);
            printToolStripButton.Text = "&Печать";
            printToolStripButton.Click += printToolStripButton_Click;
            // 
            // toolStripSeparator
            // 
            toolStripSeparator.BackColor = SystemColors.ControlDark;
            toolStripSeparator.Name = "toolStripSeparator";
            toolStripSeparator.Size = new Size(6, 42);
            // 
            // copyToolStripButton
            // 
            copyToolStripButton.BackColor = SystemColors.ControlLightLight;
            copyToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            copyToolStripButton.Image = (Image)resources.GetObject("copyToolStripButton.Image");
            copyToolStripButton.ImageTransparentColor = Color.Magenta;
            copyToolStripButton.Name = "copyToolStripButton";
            copyToolStripButton.Size = new Size(46, 36);
            copyToolStripButton.Text = "&Копировать";
            // 
            // pasteToolStripButton
            // 
            pasteToolStripButton.BackColor = SystemColors.ControlLightLight;
            pasteToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            pasteToolStripButton.Image = (Image)resources.GetObject("pasteToolStripButton.Image");
            pasteToolStripButton.ImageTransparentColor = Color.Magenta;
            pasteToolStripButton.Name = "pasteToolStripButton";
            pasteToolStripButton.Size = new Size(46, 36);
            pasteToolStripButton.Text = "&Вставить";
            // 
            // tsBtnLoad
            // 
            tsBtnLoad.BackColor = SystemColors.ControlLightLight;
            tsBtnLoad.Image = (Image)resources.GetObject("tsBtnLoad.Image");
            tsBtnLoad.ImageTransparentColor = Color.Magenta;
            tsBtnLoad.Name = "tsBtnLoad";
            tsBtnLoad.Size = new Size(254, 36);
            tsBtnLoad.Text = "Загрузить игроков";
            tsBtnLoad.Click += btnLoadPlayers_Click;
            // 
            // tsDropSheets
            // 
            tsDropSheets.BackColor = SystemColors.ControlLightLight;
            tsDropSheets.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsDropSheets.DropDownItems.AddRange(new ToolStripItem[] { toolStripComboBox1 });
            tsDropSheets.Image = (Image)resources.GetObject("tsDropSheets.Image");
            tsDropSheets.ImageTransparentColor = Color.Magenta;
            tsDropSheets.Name = "tsDropSheets";
            tsDropSheets.Size = new Size(163, 36);
            tsDropSheets.Text = "Лист: Лист1";
            tsDropSheets.ToolTipText = "Лист: Лист1";
            tsDropSheets.DropDownOpening += tsDropSheets_DropDownOpening;
            // 
            // toolStripComboBox1
            // 
            toolStripComboBox1.Name = "toolStripComboBox1";
            toolStripComboBox1.Size = new Size(359, 40);
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 42);
            // 
            // tsDropSystem
            // 
            tsDropSystem.BackColor = SystemColors.ControlLightLight;
            tsDropSystem.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsDropSystem.DropDownItems.AddRange(new ToolStripItem[] { menuSwiss, menuRoundRobin });
            tsDropSystem.Image = (Image)resources.GetObject("tsDropSystem.Image");
            tsDropSystem.ImageTransparentColor = Color.Magenta;
            tsDropSystem.Name = "tsDropSystem";
            tsDropSystem.Size = new Size(290, 36);
            tsDropSystem.Text = "Система: Швейцарская";
            // 
            // menuSwiss
            // 
            menuSwiss.Checked = true;
            menuSwiss.CheckState = CheckState.Checked;
            menuSwiss.Name = "menuSwiss";
            menuSwiss.Size = new Size(505, 44);
            menuSwiss.Text = "Швейцарская система";
            menuSwiss.Click += menuSwiss_Click;
            // 
            // menuRoundRobin
            // 
            menuRoundRobin.Name = "menuRoundRobin";
            menuRoundRobin.Size = new Size(505, 44);
            menuRoundRobin.Text = "Круговая система ( Round-robin)";
            menuRoundRobin.Click += menuRoundRobin_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 42);
            // 
            // tsSplitParings
            // 
            tsSplitParings.BackColor = SystemColors.ControlLightLight;
            tsSplitParings.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsSplitParings.DropDownItems.AddRange(new ToolStripItem[] { menuRound1, menuRoundNext });
            tsSplitParings.Image = (Image)resources.GetObject("tsSplitParings.Image");
            tsSplitParings.ImageTransparentColor = Color.Magenta;
            tsSplitParings.Name = "tsSplitParings";
            tsSplitParings.Size = new Size(279, 36);
            tsSplitParings.Text = "Жеребьевка (1-й тур)";
            tsSplitParings.ButtonClick += tsSplitParings_ButtonClick_1;
            // 
            // menuRound1
            // 
            menuRound1.Checked = true;
            menuRound1.CheckState = CheckState.Checked;
            menuRound1.Name = "menuRound1";
            menuRound1.Size = new Size(454, 44);
            menuRound1.Text = "Режим: 1-й тур";
            menuRound1.Click += menuRound1_Click;
            // 
            // menuRoundNext
            // 
            menuRoundNext.Name = "menuRoundNext";
            menuRoundNext.Size = new Size(454, 44);
            menuRoundNext.Text = "Режим: Последующие туры";
            menuRoundNext.Click += menuRoundNext_Click;
            // 
            // tsDropActions
            // 
            tsDropActions.BackColor = SystemColors.ControlLightLight;
            tsDropActions.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsDropActions.DropDownItems.AddRange(new ToolStripItem[] { menuOpenFolder, toolStripSeparator5, menuExport, menuReset, menuStripSeparator3, menuBack, toolStripSeparator6, menuImportLocal, menuUploadToGoogle, toolStripSeparator7 });
            tsDropActions.Image = (Image)resources.GetObject("tsDropActions.Image");
            tsDropActions.ImageTransparentColor = Color.Magenta;
            tsDropActions.Name = "tsDropActions";
            tsDropActions.Size = new Size(140, 36);
            tsDropActions.Text = "Действия";
            // 
            // menuOpenFolder
            // 
            menuOpenFolder.Name = "menuOpenFolder";
            menuOpenFolder.Size = new Size(606, 44);
            menuOpenFolder.Text = "Открыть папку с турнирами ";
            menuOpenFolder.Click += menuOpenFolder_Click;
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            toolStripSeparator5.Size = new Size(603, 6);
            // 
            // menuExport
            // 
            menuExport.Name = "menuExport";
            menuExport.Size = new Size(606, 44);
            menuExport.Text = "Экпорт пар в файл ( TXT / CSV )";
            menuExport.Click += btnExportPairings_Click;
            // 
            // menuReset
            // 
            menuReset.Name = "menuReset";
            menuReset.Size = new Size(606, 44);
            menuReset.Text = "Сбросить турнир";
            menuReset.Click += btnResetTournament_Click;
            // 
            // menuStripSeparator3
            // 
            menuStripSeparator3.Name = "menuStripSeparator3";
            menuStripSeparator3.Size = new Size(603, 6);
            // 
            // menuBack
            // 
            menuBack.Name = "menuBack";
            menuBack.Size = new Size(606, 44);
            menuBack.Text = "← Назад в главное меню";
            menuBack.Click += btnBackToMenu_Click;
            // 
            // toolStripSeparator6
            // 
            toolStripSeparator6.Name = "toolStripSeparator6";
            toolStripSeparator6.Size = new Size(603, 6);
            // 
            // menuImportLocal
            // 
            menuImportLocal.Name = "menuImportLocal";
            menuImportLocal.Size = new Size(606, 44);
            menuImportLocal.Text = "Открыть сохраненные пары ( TXT / CSV ) ";
            menuImportLocal.Click += menuImportLocal_Click;
            // 
            // menuUploadToGoogle
            // 
            menuUploadToGoogle.Name = "menuUploadToGoogle";
            menuUploadToGoogle.Size = new Size(606, 44);
            menuUploadToGoogle.Text = "Выгрузить пары в Google Таблицу  ";
            menuUploadToGoogle.Click += menuUploadToGoogle_Click;
            // 
            // toolStripSeparator7
            // 
            toolStripSeparator7.Name = "toolStripSeparator7";
            toolStripSeparator7.Size = new Size(603, 6);
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(6, 42);
            // 
            // clipToolStripButton
            // 
            clipToolStripButton.BackColor = SystemColors.ControlLightLight;
            clipToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            clipToolStripButton.Image = (Image)resources.GetObject("clipToolStripButton.Image");
            clipToolStripButton.ImageTransparentColor = Color.Magenta;
            clipToolStripButton.Name = "clipToolStripButton";
            clipToolStripButton.Size = new Size(46, 36);
            clipToolStripButton.Text = "&Вырезать";
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(6, 42);
            // 
            // helpToolStripButton
            // 
            helpToolStripButton.Alignment = ToolStripItemAlignment.Right;
            helpToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            helpToolStripButton.Image = (Image)resources.GetObject("helpToolStripButton.Image");
            helpToolStripButton.ImageTransparentColor = Color.Magenta;
            helpToolStripButton.Name = "helpToolStripButton";
            helpToolStripButton.Size = new Size(46, 36);
            helpToolStripButton.Text = "&Справка";
            helpToolStripButton.Click += helpToolStripButton_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.BackColor = SystemColors.ControlLightLight;
            toolStrip1.ImageScalingSize = new Size(32, 32);
            toolStrip1.Items.AddRange(new ToolStripItem[] { openToolStripButton, saveToolStripButton, printToolStripButton, clipToolStripButton, toolStripSeparator, copyToolStripButton, pasteToolStripButton, toolStripSeparator4, tsBtnLoad, tsDropSheets, toolStripSeparator1, tsDropSystem, toolStripSeparator2, tsSplitParings, tsDropActions, toolStripSeparator3, helpToolStripButton, tsTxtSearch });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(2127, 42);
            toolStrip1.TabIndex = 12;
            toolStrip1.Text = "toolStrip1";
            // 
            // tsTxtSearch
            // 
            tsTxtSearch.BackColor = SystemColors.Menu;
            tsTxtSearch.ForeColor = Color.Gray;
            tsTxtSearch.Name = "tsTxtSearch";
            tsTxtSearch.Size = new Size(350, 42);
            tsTxtSearch.Text = " 🔍 Поиск (Ctrl+F)...";
            tsTxtSearch.Click += TsTxtSearch_TextChanged;
            // 
            // openPairingsDialog
            // 
            openPairingsDialog.RestoreDirectory = true;
            // 
            // printParingsDialog
            // 
            printParingsDialog.AllowSelection = true;
            printParingsDialog.AllowSomePages = true;
            printParingsDialog.Document = printPairingsDoc;
            printParingsDialog.PrintToFile = true;
            printParingsDialog.UseEXDialog = true;
            // 
            // printPairingsDoc
            // 
            printPairingsDoc.PrintPage += printPairingsDoc_PrintPage;
            // 
            // FormOne
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            ClientSize = new Size(2127, 1350);
            Controls.Add(statusStrip1);
            Controls.Add(toolStrip1);
            Controls.Add(dgvPlayers);
            Controls.Add(lstPairings);
            Name = "FormOne";
            Text = "FormOne";
            Load += FormOne_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPlayers).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ListBox lstPairings;
        private DataGridView dgvPlayers;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblStatus;
        private ToolStripProgressBar pbStatus;
        private ToolStripButton openToolStripButton;
        private ToolStripButton saveToolStripButton;
        private ToolStripButton printToolStripButton;
        private ToolStripSeparator toolStripSeparator;
        private ToolStripButton copyToolStripButton;
        private ToolStripButton pasteToolStripButton;
        private ToolStripButton tsBtnLoad;
        private ToolStripDropDownButton tsDropSheets;
        private ToolStripComboBox toolStripComboBox1;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripDropDownButton tsDropSystem;
        private ToolStripMenuItem menuSwiss;
        private ToolStripMenuItem menuRoundRobin;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripSplitButton tsSplitParings;
        private ToolStripMenuItem menuRound1;
        private ToolStripMenuItem menuRoundNext;
        private ToolStripDropDownButton tsDropActions;
        private ToolStripMenuItem menuExport;
        private ToolStripMenuItem menuReset;
        private ToolStripSeparator menuStripSeparator3;
        private ToolStripMenuItem menuBack;
        private ToolStripMenuItem menuImportLocal;
        private ToolStripMenuItem menuUploadToGoogle;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripButton clipToolStripButton;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripButton helpToolStripButton;
        private ToolStrip toolStrip1;
        private OpenFileDialog openPairingsDialog;
        private PrintDialog printParingsDialog;
        private System.Drawing.Printing.PrintDocument printPairingsDoc;
        private ToolStripMenuItem menuOpenFolder;
        private ToolStripSeparator toolStripSeparator5;
        private ToolStripSeparator toolStripSeparator6;
        private ToolStripSeparator toolStripSeparator7;
        private ToolStripTextBox tsTxtSearch;
    }
}
