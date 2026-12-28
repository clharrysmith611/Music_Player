namespace MusicPlayer
{
    partial class Music_Player_Main_Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.mainTableLayout = new System.Windows.Forms.TableLayoutPanel();
            this.playlistGroupBox = new System.Windows.Forms.GroupBox();
            this.playListBox = new System.Windows.Forms.ListBox();
            this.controlsGroupBox = new System.Windows.Forms.GroupBox();
            this.controlsTableLayout = new System.Windows.Forms.TableLayoutPanel();
            this.addFilesButton = new System.Windows.Forms.Button();
            this.addFolderButton = new System.Windows.Forms.Button();
            this.deleteButton = new System.Windows.Forms.Button();
            this.shuffleButton = new System.Windows.Forms.Button();
            this.sortButton = new System.Windows.Forms.Button();
            this.clearButton = new System.Windows.Forms.Button();
            this.importButton = new System.Windows.Forms.Button();
            this.exportButton = new System.Windows.Forms.Button();
            this.docsLinkLabel = new System.Windows.Forms.LinkLabel();
            this.visualizerGroupBox = new System.Windows.Forms.GroupBox();
            this.visualizerHeaderLayout = new System.Windows.Forms.TableLayoutPanel();
            this.visualizerOptionsFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.logFrequencyCheckBox = new System.Windows.Forms.CheckBox();
            this.logAmplitudeCheckBox = new System.Windows.Forms.CheckBox();
            this.highFreqCheckBox = new System.Windows.Forms.CheckBox();
            this.detachSpectrumButton = new System.Windows.Forms.Button();
            this.spectrumAnalyzer = new MusicPlayer.Controls.SpectrumAnalyzer();
            this.playbackGroupBox = new System.Windows.Forms.GroupBox();
            this.playbackTableLayout = new System.Windows.Forms.TableLayoutPanel();
            this.prevButton = new System.Windows.Forms.Button();
            this.playPauseButton = new System.Windows.Forms.Button();
            this.nextButton = new System.Windows.Forms.Button();
            this.volumeLabel = new System.Windows.Forms.Label();
            this.volumeTrackBar = new System.Windows.Forms.TrackBar();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.seekTrackBar = new System.Windows.Forms.TrackBar();
            this.statusLabel = new System.Windows.Forms.Label();
            this.timeLabel = new System.Windows.Forms.Label();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.folderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
            this.importFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.exportFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.mainTableLayout.SuspendLayout();
            this.playlistGroupBox.SuspendLayout();
            this.controlsGroupBox.SuspendLayout();
            this.controlsTableLayout.SuspendLayout();
            this.visualizerGroupBox.SuspendLayout();
            this.visualizerHeaderLayout.SuspendLayout();
            this.visualizerOptionsFlow.SuspendLayout();
            this.playbackGroupBox.SuspendLayout();
            this.playbackTableLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.volumeTrackBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.seekTrackBar)).BeginInit();
            this.SuspendLayout();
            // 
            // mainTableLayout
            // 
            this.mainTableLayout.ColumnCount = 2;
            this.mainTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.mainTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.mainTableLayout.Controls.Add(this.playlistGroupBox, 0, 0);
            this.mainTableLayout.Controls.Add(this.controlsGroupBox, 1, 0);
            this.mainTableLayout.Controls.Add(this.visualizerGroupBox, 0, 1);
            this.mainTableLayout.Controls.Add(this.playbackGroupBox, 0, 2);
            this.mainTableLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainTableLayout.Location = new System.Drawing.Point(0, 0);
            this.mainTableLayout.Name = "mainTableLayout";
            this.mainTableLayout.RowCount = 3;
            this.mainTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 300F));
            this.mainTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 222F));
            this.mainTableLayout.Size = new System.Drawing.Size(1500, 920);
            this.mainTableLayout.TabIndex = 0;
            // 
            // playlistGroupBox
            // 
            this.playlistGroupBox.Controls.Add(this.playListBox);
            this.playlistGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.playlistGroupBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.playlistGroupBox.Location = new System.Drawing.Point(3, 3);
            this.playlistGroupBox.Name = "playlistGroupBox";
            this.playlistGroupBox.Size = new System.Drawing.Size(834, 324);
            this.playlistGroupBox.TabIndex = 0;
            this.playlistGroupBox.TabStop = false;
            this.playlistGroupBox.Text = "Playlist";
            // 
            // playListBox
            // 
            this.playListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.playListBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.playListBox.FormattingEnabled = true;
            this.playListBox.HorizontalScrollbar = true;
            this.playListBox.ItemHeight = 15;
            this.playListBox.Location = new System.Drawing.Point(3, 22);
            this.playListBox.Name = "playListBox";
            this.playListBox.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.playListBox.Size = new System.Drawing.Size(828, 299);
            this.playListBox.TabIndex = 0;
            this.playListBox.SelectedIndexChanged += new System.EventHandler(this.PlayListBox_SelectedIndexChanged);
            // 
            // controlsGroupBox
            // 
            this.controlsGroupBox.Controls.Add(this.controlsTableLayout);
            this.controlsGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.controlsGroupBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.controlsGroupBox.Location = new System.Drawing.Point(843, 3);
            this.controlsGroupBox.Name = "controlsGroupBox";
            this.mainTableLayout.SetRowSpan(this.controlsGroupBox, 2);
            this.controlsGroupBox.Size = new System.Drawing.Size(354, 474);
            this.controlsGroupBox.TabIndex = 1;
            this.controlsGroupBox.TabStop = false;
            this.controlsGroupBox.Text = "Playlist Controls";
            // 
            // controlsTableLayout
            // 
            this.controlsTableLayout.ColumnCount = 1;
            this.controlsTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.controlsTableLayout.Controls.Add(this.addFilesButton, 0, 0);
            this.controlsTableLayout.Controls.Add(this.addFolderButton, 0, 1);
            this.controlsTableLayout.Controls.Add(this.deleteButton, 0, 2);
            this.controlsTableLayout.Controls.Add(this.shuffleButton, 0, 3);
            this.controlsTableLayout.Controls.Add(this.sortButton, 0, 4);
            this.controlsTableLayout.Controls.Add(this.clearButton, 0, 5);
            this.controlsTableLayout.Controls.Add(this.importButton, 0, 6);
            this.controlsTableLayout.Controls.Add(this.exportButton, 0, 7);
            this.controlsTableLayout.Controls.Add(this.docsLinkLabel, 0, 8);
            this.controlsTableLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.controlsTableLayout.Location = new System.Drawing.Point(3, 22);
            this.controlsTableLayout.Name = "controlsTableLayout";
            this.controlsTableLayout.RowCount = 9;
            this.controlsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.controlsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.controlsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.controlsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.controlsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.controlsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.controlsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.controlsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.controlsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.controlsTableLayout.Size = new System.Drawing.Size(348, 449);
            this.controlsTableLayout.TabIndex = 0;
            // 
            // addFilesButton
            // 
            this.addFilesButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.addFilesButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.addFilesButton.Location = new System.Drawing.Point(3, 3);
            this.addFilesButton.Name = "addFilesButton";
            this.addFilesButton.Size = new System.Drawing.Size(342, 50);
            this.addFilesButton.TabIndex = 0;
            this.addFilesButton.Text = "➕ Add Files";
            this.addFilesButton.UseVisualStyleBackColor = true;
            this.addFilesButton.Click += new System.EventHandler(this.AddFilesButton_Click);
            // 
            // addFolderButton
            // 
            this.addFolderButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.addFolderButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.addFolderButton.Location = new System.Drawing.Point(3, 59);
            this.addFolderButton.Name = "addFolderButton";
            this.addFolderButton.Size = new System.Drawing.Size(342, 50);
            this.addFolderButton.TabIndex = 1;
            this.addFolderButton.Text = "📁 Add Folder";
            this.addFolderButton.UseVisualStyleBackColor = true;
            this.addFolderButton.Click += new System.EventHandler(this.AddFolderButton_Click);
            // 
            // deleteButton
            // 
            this.deleteButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.deleteButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.deleteButton.Location = new System.Drawing.Point(3, 115);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(342, 50);
            this.deleteButton.TabIndex = 2;
            this.deleteButton.Text = "🗑️ Delete Selected";
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Click += new System.EventHandler(this.DeleteButton_Click);
            // 
            // shuffleButton
            // 
            this.shuffleButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.shuffleButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.shuffleButton.Location = new System.Drawing.Point(3, 171);
            this.shuffleButton.Name = "shuffleButton";
            this.shuffleButton.Size = new System.Drawing.Size(342, 50);
            this.shuffleButton.TabIndex = 3;
            this.shuffleButton.Text = "🔀 Shuffle";
            this.shuffleButton.UseVisualStyleBackColor = true;
            this.shuffleButton.Click += new System.EventHandler(this.ShuffleButton_Click);
            // 
            // sortButton
            // 
            this.sortButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sortButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.sortButton.Location = new System.Drawing.Point(3, 227);
            this.sortButton.Name = "sortButton";
            this.sortButton.Size = new System.Drawing.Size(342, 50);
            this.sortButton.TabIndex = 4;
            this.sortButton.Text = "🔤 Sort";
            this.sortButton.UseVisualStyleBackColor = true;
            this.sortButton.Click += new System.EventHandler(this.SortButton_Click);
            // 
            // clearButton
            // 
            this.clearButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clearButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.clearButton.Location = new System.Drawing.Point(3, 283);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(342, 50);
            this.clearButton.TabIndex = 5;
            this.clearButton.Text = "🧹 Clear All";
            this.clearButton.UseVisualStyleBackColor = true;
            this.clearButton.Click += new System.EventHandler(this.ClearButton_Click);
            // 
            // importButton
            // 
            this.importButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.importButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.importButton.Location = new System.Drawing.Point(3, 339);
            this.importButton.Name = "importButton";
            this.importButton.Size = new System.Drawing.Size(342, 50);
            this.importButton.TabIndex = 6;
            this.importButton.Text = "📥 Import Playlist";
            this.importButton.UseVisualStyleBackColor = true;
            this.importButton.Click += new System.EventHandler(this.ImportButton_Click);
            // 
            // exportButton
            // 
            this.exportButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.exportButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.exportButton.Location = new System.Drawing.Point(3, 395);
            this.exportButton.Name = "exportButton";
            this.exportButton.Size = new System.Drawing.Size(342, 51);
            this.exportButton.TabIndex = 7;
            this.exportButton.Text = "📤 Export Playlist";
            this.exportButton.UseVisualStyleBackColor = true;
            this.exportButton.Click += new System.EventHandler(this.ExportButton_Click);
            // 
            // docsLinkLabel
            // 
            this.docsLinkLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.docsLinkLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.docsLinkLabel.Name = "docsLinkLabel";
            this.docsLinkLabel.TabIndex = 8;
            this.docsLinkLabel.TabStop = true;
            this.docsLinkLabel.Text = "📖 Documentation (README on GitHub)";
            this.docsLinkLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.docsLinkLabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.DocsLinkLabel_LinkClicked);
            // 
            // visualizerGroupBox
            // 
            this.visualizerGroupBox.Controls.Add(this.spectrumAnalyzer);
            this.visualizerGroupBox.Controls.Add(this.visualizerHeaderLayout);
            this.visualizerGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visualizerGroupBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.visualizerGroupBox.Location = new System.Drawing.Point(3, 333);
            this.visualizerGroupBox.Name = "visualizerGroupBox";
            this.visualizerGroupBox.Size = new System.Drawing.Size(834, 294);
            this.visualizerGroupBox.TabIndex = 2;
            this.visualizerGroupBox.TabStop = false;
            this.visualizerGroupBox.Text = "Audio Visualizer";
            // 
            // visualizerHeaderLayout
            // 
            this.visualizerHeaderLayout.AutoSize = true;
            this.visualizerHeaderLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.visualizerHeaderLayout.ColumnCount = 2;
            this.visualizerHeaderLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.visualizerHeaderLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.visualizerHeaderLayout.Controls.Add(this.visualizerOptionsFlow, 0, 0);
            this.visualizerHeaderLayout.Controls.Add(this.detachSpectrumButton, 1, 0);
            this.visualizerHeaderLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.visualizerHeaderLayout.Location = new System.Drawing.Point(3, 22);
            this.visualizerHeaderLayout.Name = "visualizerHeaderLayout";
            this.visualizerHeaderLayout.RowCount = 1;
            this.visualizerHeaderLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.visualizerHeaderLayout.Size = new System.Drawing.Size(828, 50);
            this.visualizerHeaderLayout.TabIndex = 1;
            // 
            // visualizerOptionsFlow
            // 
            this.visualizerOptionsFlow.AutoSize = true;
            this.visualizerOptionsFlow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.visualizerOptionsFlow.Controls.Add(this.logFrequencyCheckBox);
            this.visualizerOptionsFlow.Controls.Add(this.logAmplitudeCheckBox);
            this.visualizerOptionsFlow.Controls.Add(this.highFreqCheckBox);
            this.visualizerOptionsFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visualizerOptionsFlow.Location = new System.Drawing.Point(0, 0);
            this.visualizerOptionsFlow.Margin = new System.Windows.Forms.Padding(0);
            this.visualizerOptionsFlow.Name = "visualizerOptionsFlow";
            this.visualizerOptionsFlow.Size = new System.Drawing.Size(578, 50);
            this.visualizerOptionsFlow.TabIndex = 0;
            // 
            // logFrequencyCheckBox
            // 
            this.logFrequencyCheckBox.AutoSize = true;
            this.logFrequencyCheckBox.Checked = true;
            this.logFrequencyCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.logFrequencyCheckBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.logFrequencyCheckBox.Margin = new System.Windows.Forms.Padding(6, 8, 10, 8);
            this.logFrequencyCheckBox.Name = "logFrequencyCheckBox";
            this.logFrequencyCheckBox.Size = new System.Drawing.Size(175, 24);
            this.logFrequencyCheckBox.TabIndex = 1;
            this.logFrequencyCheckBox.Text = "Log Frequency Scale";
            this.logFrequencyCheckBox.UseVisualStyleBackColor = true;
            this.logFrequencyCheckBox.CheckedChanged += new System.EventHandler(this.LogFrequencyCheckBox_CheckedChanged);
            // 
            // logAmplitudeCheckBox
            // 
            this.logAmplitudeCheckBox.AutoSize = true;
            this.logAmplitudeCheckBox.Checked = true;
            this.logAmplitudeCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.logAmplitudeCheckBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.logAmplitudeCheckBox.Margin = new System.Windows.Forms.Padding(6, 8, 10, 8);
            this.logAmplitudeCheckBox.Name = "logAmplitudeCheckBox";
            this.logAmplitudeCheckBox.Size = new System.Drawing.Size(180, 24);
            this.logAmplitudeCheckBox.TabIndex = 2;
            this.logAmplitudeCheckBox.Text = "Log Amplitude Scale";
            this.logAmplitudeCheckBox.UseVisualStyleBackColor = true;
            this.logAmplitudeCheckBox.CheckedChanged += new System.EventHandler(this.LogAmplitudeCheckBox_CheckedChanged);
            // 
            // highFreqCheckBox
            // 
            this.highFreqCheckBox.AutoSize = true;
            this.highFreqCheckBox.Checked = true;
            this.highFreqCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.highFreqCheckBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.highFreqCheckBox.Margin = new System.Windows.Forms.Padding(6, 8, 10, 8);
            this.highFreqCheckBox.Name = "highFreqCheckBox";
            this.highFreqCheckBox.Size = new System.Drawing.Size(190, 24);
            this.highFreqCheckBox.TabIndex = 3;
            this.highFreqCheckBox.Text = "High Frequency (20kHz)";
            this.highFreqCheckBox.UseVisualStyleBackColor = true;
            this.highFreqCheckBox.CheckedChanged += new System.EventHandler(this.HighFreqCheckBox_CheckedChanged);
            // 
            // detachSpectrumButton
            // 
            this.detachSpectrumButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.detachSpectrumButton.AutoSize = true;
            this.detachSpectrumButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.detachSpectrumButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.detachSpectrumButton.FlatAppearance.BorderSize = 0;
            this.detachSpectrumButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(84)))), ((int)(((byte)(153)))));
            this.detachSpectrumButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(99)))), ((int)(((byte)(177)))));
            this.detachSpectrumButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.detachSpectrumButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.detachSpectrumButton.ForeColor = System.Drawing.Color.White;
            this.detachSpectrumButton.Location = new System.Drawing.Point(584, 5);
            this.detachSpectrumButton.Margin = new System.Windows.Forms.Padding(6, 3, 3, 3);
            this.detachSpectrumButton.MinimumSize = new System.Drawing.Size(240, 40);
            this.detachSpectrumButton.Name = "detachSpectrumButton";
            this.detachSpectrumButton.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.detachSpectrumButton.Size = new System.Drawing.Size(240, 40);
            this.detachSpectrumButton.TabIndex = 4;
            this.detachSpectrumButton.Text = "📊  Pop Out Visualizer  ↗";
            this.detachSpectrumButton.UseVisualStyleBackColor = false;
            this.detachSpectrumButton.Click += new System.EventHandler(this.DetachSpectrumButton_Click);
            // 
            // spectrumAnalyzer
            // 
            this.spectrumAnalyzer.BackColor = System.Drawing.Color.Black;
            this.spectrumAnalyzer.BarColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.spectrumAnalyzer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spectrumAnalyzer.Location = new System.Drawing.Point(3, 72);
            this.spectrumAnalyzer.MinimumSize = new System.Drawing.Size(200, 100);
            this.spectrumAnalyzer.Name = "spectrumAnalyzer";
            this.spectrumAnalyzer.PeakColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.spectrumAnalyzer.Size = new System.Drawing.Size(828, 219);
            this.spectrumAnalyzer.TabIndex = 0;
            // 
            // playbackGroupBox
            // 
            this.playbackGroupBox.Controls.Add(this.playbackTableLayout);
            this.mainTableLayout.SetColumnSpan(this.playbackGroupBox, 2);
            this.playbackGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.playbackGroupBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.playbackGroupBox.Location = new System.Drawing.Point(3, 483);
            this.playbackGroupBox.Name = "playbackGroupBox";
            this.playbackGroupBox.Size = new System.Drawing.Size(1194, 214);
            this.playbackGroupBox.TabIndex = 3;
            this.playbackGroupBox.TabStop = false;
            this.playbackGroupBox.Text = "Playback Controls";
            // 
            // playbackTableLayout
            // 
            this.playbackTableLayout.ColumnCount = 5;
            this.playbackTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.playbackTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.playbackTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.playbackTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.playbackTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.playbackTableLayout.Controls.Add(this.prevButton, 0, 0);
            this.playbackTableLayout.Controls.Add(this.playPauseButton, 1, 0);
            this.playbackTableLayout.Controls.Add(this.nextButton, 2, 0);
            this.playbackTableLayout.Controls.Add(this.volumeLabel, 3, 0);
            this.playbackTableLayout.Controls.Add(this.volumeTrackBar, 4, 0);
            this.playbackTableLayout.Controls.Add(this.progressBar, 0, 1);
            this.playbackTableLayout.Controls.Add(this.seekTrackBar, 0, 2);
            this.playbackTableLayout.Controls.Add(this.statusLabel, 0, 3);
            this.playbackTableLayout.Controls.Add(this.timeLabel, 4, 3);
            this.playbackTableLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.playbackTableLayout.Location = new System.Drawing.Point(3, 22);
            this.playbackTableLayout.Name = "playbackTableLayout";
            this.playbackTableLayout.RowCount = 4;
            this.playbackTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.playbackTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.playbackTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.playbackTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.playbackTableLayout.Size = new System.Drawing.Size(1188, 189);
            this.playbackTableLayout.TabIndex = 0;
            // 
            // prevButton
            // 
            this.prevButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prevButton.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.prevButton.Location = new System.Drawing.Point(3, 3);
            this.prevButton.Name = "prevButton";
            this.prevButton.Size = new System.Drawing.Size(215, 54);
            this.prevButton.TabIndex = 0;
            this.prevButton.Text = "⏮️ Previous";
            this.prevButton.UseVisualStyleBackColor = true;
            this.prevButton.Click += new System.EventHandler(this.PrevButton_Click);
            // 
            // playPauseButton
            // 
            this.playPauseButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.playPauseButton.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.playPauseButton.Location = new System.Drawing.Point(224, 3);
            this.playPauseButton.Name = "playPauseButton";
            this.playPauseButton.Size = new System.Drawing.Size(215, 54);
            this.playPauseButton.TabIndex = 1;
            this.playPauseButton.Text = "▶️ Play";
            this.playPauseButton.UseVisualStyleBackColor = true;
            this.playPauseButton.Click += new System.EventHandler(this.PlayPauseButton_Click);
            // 
            // nextButton
            // 
            this.nextButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nextButton.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.nextButton.Location = new System.Drawing.Point(445, 3);
            this.nextButton.Name = "nextButton";
            this.nextButton.Size = new System.Drawing.Size(215, 54);
            this.nextButton.TabIndex = 2;
            this.nextButton.Text = "Next ⏭️";
            this.nextButton.UseVisualStyleBackColor = true;
            this.nextButton.Click += new System.EventHandler(this.NextButton_Click);
            // 
            // volumeLabel
            // 
            this.volumeLabel.AutoSize = true;
            this.volumeLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.volumeLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.volumeLabel.Location = new System.Drawing.Point(666, 0);
            this.volumeLabel.Name = "volumeLabel";
            this.volumeLabel.Size = new System.Drawing.Size(74, 60);
            this.volumeLabel.TabIndex = 3;
            this.volumeLabel.Text = "🔊 100%";
            this.volumeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // volumeTrackBar
            // 
            this.volumeTrackBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.volumeTrackBar.Location = new System.Drawing.Point(746, 3);
            this.volumeTrackBar.Maximum = 100;
            this.volumeTrackBar.Name = "volumeTrackBar";
            this.volumeTrackBar.Size = new System.Drawing.Size(439, 54);
            this.volumeTrackBar.TabIndex = 4;
            this.volumeTrackBar.TickFrequency = 10;
            this.volumeTrackBar.Value = 100;
            this.volumeTrackBar.Scroll += new System.EventHandler(this.VolumeTrackBar_Scroll);
            // 
            // progressBar
            // 
            this.playbackTableLayout.SetColumnSpan(this.progressBar, 5);
            this.progressBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.progressBar.Location = new System.Drawing.Point(3, 63);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(1182, 24);
            this.progressBar.TabIndex = 5;
            // 
            // seekTrackBar
            // 
            this.playbackTableLayout.SetColumnSpan(this.seekTrackBar, 5);
            this.seekTrackBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.seekTrackBar.Location = new System.Drawing.Point(3, 93);
            this.seekTrackBar.Maximum = 100;
            this.seekTrackBar.Name = "seekTrackBar";
            this.seekTrackBar.Size = new System.Drawing.Size(1182, 54);
            this.seekTrackBar.TabIndex = 6;
            this.seekTrackBar.TickStyle = System.Windows.Forms.TickStyle.Both;
            this.seekTrackBar.Scroll += new System.EventHandler(this.SeekTrackBar_Scroll);
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.playbackTableLayout.SetColumnSpan(this.statusLabel, 4);
            this.statusLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.statusLabel.Location = new System.Drawing.Point(3, 150);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(737, 39);
            this.statusLabel.TabIndex = 7;
            this.statusLabel.Text = "Ready";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // timeLabel
            // 
            this.timeLabel.AutoSize = true;
            this.timeLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.timeLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.timeLabel.Location = new System.Drawing.Point(746, 150);
            this.timeLabel.Name = "timeLabel";
            this.timeLabel.Size = new System.Drawing.Size(439, 39);
            this.timeLabel.TabIndex = 8;
            this.timeLabel.Text = "0:00 / 0:00";
            this.timeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // openFileDialog
            // 
            this.openFileDialog.DefaultExt = "mp3";
            this.openFileDialog.Filter = "Audio Files|*.mp3;*.wav;*.wma;*.aac;*.flac;*.m4a|All Files|*.*";
            this.openFileDialog.Multiselect = true;
            this.openFileDialog.Title = "Select Audio Files";
            // 
            // folderBrowserDialog
            // 
            this.folderBrowserDialog.Description = "Select a folder containing audio files";
            // 
            // importFileDialog
            // 
            this.importFileDialog.DefaultExt = "json";
            this.importFileDialog.FileName = "playlist.json";
            this.importFileDialog.Filter = "JSON Files|*.json|All Files|*.*";
            this.importFileDialog.Title = "Import Playlist";
            // 
            // exportFileDialog
            // 
            this.exportFileDialog.DefaultExt = "json";
            this.exportFileDialog.FileName = "playlist.json";
            this.exportFileDialog.Filter = "JSON Files|*.json|All Files|*.*";
            this.exportFileDialog.Title = "Export Playlist";
            // 
            // Music_Player_Main_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1500, 920);
            this.Controls.Add(this.mainTableLayout);
            this.MinimumSize = new System.Drawing.Size(900, 720);
            this.Name = "Music_Player_Main_Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Modern Music Player";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Music_Player_Main_Form_FormClosing);
            this.Load += new System.EventHandler(this.Music_Player_Main_Form_Load);
            this.mainTableLayout.ResumeLayout(false);
            this.playlistGroupBox.ResumeLayout(false);
            this.controlsGroupBox.ResumeLayout(false);
            this.controlsTableLayout.ResumeLayout(false);
            this.visualizerGroupBox.ResumeLayout(false);
            this.visualizerGroupBox.PerformLayout();
            this.visualizerHeaderLayout.ResumeLayout(false);
            this.visualizerHeaderLayout.PerformLayout();
            this.visualizerOptionsFlow.ResumeLayout(false);
            this.visualizerOptionsFlow.PerformLayout();
            this.playbackGroupBox.ResumeLayout(false);
            this.playbackTableLayout.ResumeLayout(false);
            this.playbackTableLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.volumeTrackBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.seekTrackBar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel mainTableLayout;
        private System.Windows.Forms.GroupBox playlistGroupBox;
        private System.Windows.Forms.ListBox playListBox;
        private System.Windows.Forms.GroupBox controlsGroupBox;
        private System.Windows.Forms.TableLayoutPanel controlsTableLayout;
        private System.Windows.Forms.Button addFilesButton;
        private System.Windows.Forms.Button addFolderButton;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Button shuffleButton;
        private System.Windows.Forms.Button sortButton;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.Button importButton;
        private System.Windows.Forms.Button exportButton;
        private System.Windows.Forms.LinkLabel docsLinkLabel;
        private System.Windows.Forms.GroupBox visualizerGroupBox;
        private System.Windows.Forms.TableLayoutPanel visualizerHeaderLayout;
        private System.Windows.Forms.FlowLayoutPanel visualizerOptionsFlow;
        private System.Windows.Forms.CheckBox logFrequencyCheckBox;
        private System.Windows.Forms.CheckBox logAmplitudeCheckBox;
        private System.Windows.Forms.CheckBox highFreqCheckBox;
        private System.Windows.Forms.Button detachSpectrumButton;
        private Controls.SpectrumAnalyzer spectrumAnalyzer;
        private System.Windows.Forms.GroupBox playbackGroupBox;
        private System.Windows.Forms.TableLayoutPanel playbackTableLayout;
        private System.Windows.Forms.Button prevButton;
        private System.Windows.Forms.Button playPauseButton;
        private System.Windows.Forms.Button nextButton;
        private System.Windows.Forms.Label volumeLabel;
        private System.Windows.Forms.TrackBar volumeTrackBar;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.TrackBar seekTrackBar;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Label timeLabel;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog;
        private System.Windows.Forms.OpenFileDialog importFileDialog;
        private System.Windows.Forms.SaveFileDialog exportFileDialog;
    }
}


