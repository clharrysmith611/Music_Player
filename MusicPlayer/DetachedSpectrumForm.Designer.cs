namespace MusicPlayer
{
    partial class DetachedSpectrumForm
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
            this.mainTableLayout = new System.Windows.Forms.TableLayoutPanel();
            this.settingsPanel = new System.Windows.Forms.Panel();
            this.logFrequencyCheckBox = new System.Windows.Forms.CheckBox();
            this.logAmplitudeCheckBox = new System.Windows.Forms.CheckBox();
            this.highFreqCheckBox = new System.Windows.Forms.CheckBox();
            this.detachedSpectrumAnalyzer = new MusicPlayer.Controls.SpectrumAnalyzer();
            this.mainTableLayout.SuspendLayout();
            this.settingsPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainTableLayout
            // 
            this.mainTableLayout.ColumnCount = 1;
            this.mainTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainTableLayout.Controls.Add(this.settingsPanel, 0, 0);
            this.mainTableLayout.Controls.Add(this.detachedSpectrumAnalyzer, 0, 1);
            this.mainTableLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainTableLayout.Location = new System.Drawing.Point(0, 0);
            this.mainTableLayout.Name = "mainTableLayout";
            this.mainTableLayout.RowCount = 2;
            this.mainTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.mainTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainTableLayout.Size = new System.Drawing.Size(1200, 700);
            this.mainTableLayout.TabIndex = 0;
            // 
            // settingsPanel
            // 
            this.settingsPanel.Controls.Add(this.highFreqCheckBox);
            this.settingsPanel.Controls.Add(this.logAmplitudeCheckBox);
            this.settingsPanel.Controls.Add(this.logFrequencyCheckBox);
            this.settingsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsPanel.Location = new System.Drawing.Point(3, 3);
            this.settingsPanel.Name = "settingsPanel";
            this.settingsPanel.Size = new System.Drawing.Size(1194, 44);
            this.settingsPanel.TabIndex = 0;
            // 
            // logFrequencyCheckBox
            // 
            this.logFrequencyCheckBox.AutoSize = true;
            this.logFrequencyCheckBox.Checked = true;
            this.logFrequencyCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.logFrequencyCheckBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.logFrequencyCheckBox.Location = new System.Drawing.Point(12, 10);
            this.logFrequencyCheckBox.Name = "logFrequencyCheckBox";
            this.logFrequencyCheckBox.Size = new System.Drawing.Size(175, 24);
            this.logFrequencyCheckBox.TabIndex = 0;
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
            this.logAmplitudeCheckBox.Location = new System.Drawing.Point(280, 10);
            this.logAmplitudeCheckBox.Name = "logAmplitudeCheckBox";
            this.logAmplitudeCheckBox.Size = new System.Drawing.Size(180, 24);
            this.logAmplitudeCheckBox.TabIndex = 1;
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
            this.highFreqCheckBox.Location = new System.Drawing.Point(550, 10);
            this.highFreqCheckBox.Name = "highFreqCheckBox";
            this.highFreqCheckBox.Size = new System.Drawing.Size(190, 24);
            this.highFreqCheckBox.TabIndex = 2;
            this.highFreqCheckBox.Text = "High Frequency (20kHz)";
            this.highFreqCheckBox.UseVisualStyleBackColor = true;
            this.highFreqCheckBox.CheckedChanged += new System.EventHandler(this.HighFreqCheckBox_CheckedChanged);
            // 
            // detachedSpectrumAnalyzer
            // 
            this.detachedSpectrumAnalyzer.BackColor = System.Drawing.Color.Black;
            this.detachedSpectrumAnalyzer.BarColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.detachedSpectrumAnalyzer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.detachedSpectrumAnalyzer.Location = new System.Drawing.Point(3, 53);
            this.detachedSpectrumAnalyzer.MinimumSize = new System.Drawing.Size(200, 100);
            this.detachedSpectrumAnalyzer.Name = "detachedSpectrumAnalyzer";
            this.detachedSpectrumAnalyzer.PeakColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.detachedSpectrumAnalyzer.Size = new System.Drawing.Size(1194, 644);
            this.detachedSpectrumAnalyzer.TabIndex = 1;
            // 
            // DetachedSpectrumForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.mainTableLayout);
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "DetachedSpectrumForm";
            this.Text = "Detached Spectrum";
            this.mainTableLayout.ResumeLayout(false);
            this.settingsPanel.ResumeLayout(false);
            this.settingsPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel mainTableLayout;
        private System.Windows.Forms.Panel settingsPanel;
        private System.Windows.Forms.CheckBox logFrequencyCheckBox;
        private System.Windows.Forms.CheckBox logAmplitudeCheckBox;
        private System.Windows.Forms.CheckBox highFreqCheckBox;
        private Controls.SpectrumAnalyzer detachedSpectrumAnalyzer;
    }
}
