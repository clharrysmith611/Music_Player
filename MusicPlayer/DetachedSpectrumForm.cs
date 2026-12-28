using System;
using System.ComponentModel;
using System.Windows.Forms;
using MusicPlayer.Controls;

namespace MusicPlayer
{
    public partial class DetachedSpectrumForm : Form
    {
        public event EventHandler SettingsChanged;

        public DetachedSpectrumForm()
        {
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
        }

        public SpectrumAnalyzer Analyzer => detachedSpectrumAnalyzer;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool UseLogFrequency
        {
            get { return logFrequencyCheckBox.Checked; }
            set { logFrequencyCheckBox.Checked = value; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool UseLogAmplitude
        {
            get { return logAmplitudeCheckBox.Checked; }
            set { logAmplitudeCheckBox.Checked = value; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool UseHighFrequency
        {
            get { return highFreqCheckBox.Checked; }
            set { highFreqCheckBox.Checked = value; }
        }

        private void LogFrequencyCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            SettingsChanged?.Invoke(this, EventArgs.Empty);
        }

        private void LogAmplitudeCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            SettingsChanged?.Invoke(this, EventArgs.Empty);
        }

        private void HighFreqCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            SettingsChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
