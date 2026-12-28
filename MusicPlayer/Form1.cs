using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MusicPlayer.Models;
using MusicPlayer.Services;
using Newtonsoft.Json;

namespace MusicPlayer
{
    public partial class Music_Player_Main_Form : Form
    {
        private const string DocumentationUrl = "https://github.com/clharrysmith611/Music_Player/blob/main/README.md";

        private readonly string playlistFilePath;
        private readonly AudioService audioService;
        private readonly System.Windows.Forms.Timer updateTimer;
        private readonly Random random;
        
        private PlaylistData playlist;
        private DetachedSpectrumForm detachedSpectrumForm;
        private int currentPlayIndex = -1;
        private bool isUserSeeking = false;
        private bool isPlaying = false;
        private bool isUpdatingSelection = false;
        private bool isSyncingVisualizerSettings = false;

        public Music_Player_Main_Form()
        {
            InitializeComponent();

            // Set up AppData directory for playlist storage
            string appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "MusicPlayer");
            
            // Create directory if it doesn't exist
            if (!Directory.Exists(appDataPath))
            {
                Directory.CreateDirectory(appDataPath);
            }
            
            playlistFilePath = Path.Combine(appDataPath, "playlist.json");

            audioService = new AudioService();
            audioService.PlaybackStopped += AudioService_PlaybackStopped;
            audioService.FftCalculated += AudioService_FftCalculated;

            updateTimer = new System.Windows.Forms.Timer();
            updateTimer.Interval = 100;
            updateTimer.Tick += UpdateTimer_Tick;

            random = new Random();
            playlist = new PlaylistData();

            LoadPlaylist();
            UpdatePlaylistDisplay();
        }

        #region Playlist Management

        private void LoadPlaylist()
        {
            try
            {
                if (File.Exists(playlistFilePath))
                {
                    string json = File.ReadAllText(playlistFilePath);
                    playlist = JsonConvert.DeserializeObject<PlaylistData>(json) ?? new PlaylistData();
                    currentPlayIndex = playlist.LastPlayedIndex;
                }
                else
                {
                    playlist = new PlaylistData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading playlist: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                playlist = new PlaylistData();
            }
        }

        private void SavePlaylist()
        {
            try
            {
                playlist.LastPlayedIndex = currentPlayIndex;
                playlist.LastModified = DateTime.Now;
                string json = JsonConvert.SerializeObject(playlist, Formatting.Indented);
                File.WriteAllText(playlistFilePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving playlist: {ex.Message}");
            }
        }

        private void UpdatePlaylistDisplay()
        {
            int selectedIndex = playListBox.SelectedIndex;
            playListBox.Items.Clear();
            
            foreach (var item in playlist.Items)
            {
                playListBox.Items.Add(item);
            }

            if (selectedIndex >= 0 && selectedIndex < playListBox.Items.Count)
            {
                playListBox.SelectedIndex = selectedIndex;
            }

            SavePlaylist();
        }

        #endregion

        #region Playback Control

        private void PlaySong(int index)
        {
            if (index < 0 || index >= playlist.Items.Count)
                return;

            try
            {
                currentPlayIndex = index;
                PlaylistItem item = playlist.Items[index];

                if (!File.Exists(item.FilePath))
                {
                    statusLabel.Text = $"File not found: {item.Title}";
                    return;
                }

                audioService.Play(item.FilePath);
                isPlaying = true;
                playPauseButton.Text = "⏸️ Pause";
                statusLabel.Text = $"Playing: {item}";
                
                // Prevent reentrant calls when updating selection
                isUpdatingSelection = true;
                playListBox.ClearSelected();
                playListBox.SelectedIndex = index;
                isUpdatingSelection = false;
                
                spectrumAnalyzer.Start();
                if (detachedSpectrumForm != null && !detachedSpectrumForm.IsDisposed)
                {
                    detachedSpectrumForm.Analyzer.Start();
                }

                updateTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error playing file: {ex.Message}", "Playback Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                StopPlayback();
            }
        }

        private void StopPlayback()
        {
            audioService.Stop();
            isPlaying = false;
            playPauseButton.Text = "▶️ Play";
            statusLabel.Text = "Stopped";
            progressBar.Value = 0;
            seekTrackBar.Value = 0;
            timeLabel.Text = "0:00 / 0:00";
            spectrumAnalyzer.Stop();
            if (detachedSpectrumForm != null && !detachedSpectrumForm.IsDisposed)
            {
                detachedSpectrumForm.Analyzer.Stop();
            }

            updateTimer.Stop();
            SavePlaylist();
        }

        private void PlayNext()
        {
            if (playlist.Items.Count == 0)
                return;

            currentPlayIndex++;
            if (currentPlayIndex >= playlist.Items.Count)
                currentPlayIndex = 0;

            PlaySong(currentPlayIndex);
        }

        private void PlayPrevious()
        {
            if (playlist.Items.Count == 0)
                return;

            currentPlayIndex--;
            if (currentPlayIndex < 0)
                currentPlayIndex = playlist.Items.Count - 1;

            PlaySong(currentPlayIndex);
        }

        #endregion

        #region Event Handlers - Playback

        private void PlayPauseButton_Click(object sender, EventArgs e)
        {
            if (!isPlaying)
            {
                if (audioService.PlaybackState == NAudio.Wave.PlaybackState.Paused)
                {
                    audioService.Resume();
                    isPlaying = true;
                    playPauseButton.Text = "⏸️ Pause";
                    spectrumAnalyzer.Start();
                    if (detachedSpectrumForm != null && !detachedSpectrumForm.IsDisposed)
                    {
                        detachedSpectrumForm.Analyzer.Start();
                    }

                    updateTimer.Start();
                }
                else
                {
                    if (currentPlayIndex < 0 && playlist.Items.Count > 0)
                        currentPlayIndex = 0;
                    
                    PlaySong(currentPlayIndex);
                }
            }
            else
            {
                audioService.Pause();
                isPlaying = false;
                playPauseButton.Text = "▶️ Play";
                spectrumAnalyzer.Stop();
                if (detachedSpectrumForm != null && !detachedSpectrumForm.IsDisposed)
                {
                    detachedSpectrumForm.Analyzer.Stop();
                }

                updateTimer.Stop();
            }
        }

        private void PrevButton_Click(object sender, EventArgs e)
        {
            PlayPrevious();
        }

        private void NextButton_Click(object sender, EventArgs e)
        {
            PlayNext();
        }

        private void SeekTrackBar_Scroll(object sender, EventArgs e)
        {
            if (audioService.PlaybackState == NAudio.Wave.PlaybackState.Stopped)
                return;

            isUserSeeking = true;
            double position = (seekTrackBar.Value / 100.0) * audioService.TotalDuration;
            audioService.CurrentPosition = position;
            isUserSeeking = false;
        }

        private void VolumeTrackBar_Scroll(object sender, EventArgs e)
        {
            float volume = volumeTrackBar.Value / 100f;
            audioService.Volume = volume;
            volumeLabel.Text = $"🔊 {volumeTrackBar.Value}%";
        }

        private void UpdateTimer_Tick(object sender, EventArgs e)
        {
            if (audioService.PlaybackState == NAudio.Wave.PlaybackState.Stopped || isUserSeeking)
                return;

            double current = audioService.CurrentPosition;
            double total = audioService.TotalDuration;

            if (total > 0)
            {
                int percentage = (int)((current / total) * 100);
                progressBar.Value = Math.Min(100, Math.Max(0, percentage));
                seekTrackBar.Value = Math.Min(100, Math.Max(0, percentage));

                timeLabel.Text = $"{FormatTime(current)} / {FormatTime(total)}";
            }
        }

        private string FormatTime(double seconds)
        {
            TimeSpan time = TimeSpan.FromSeconds(seconds);
            return time.Hours > 0 
                ? $"{(int)time.TotalHours}:{time.Minutes:D2}:{time.Seconds:D2}"
                : $"{time.Minutes}:{time.Seconds:D2}";
        }

        private void AudioService_PlaybackStopped(object sender, EventArgs e)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => AudioService_PlaybackStopped(sender, e)));
                return;
            }

            if (isPlaying)
            {
                PlayNext();
            }
        }

        private void AudioService_FftCalculated(object sender, FftEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => AudioService_FftCalculated(sender, e)));
                return;
            }

            // Apply scale settings from checkboxes
            e.UseLogFrequency = logFrequencyCheckBox.Checked;
            e.UseLogAmplitude = logAmplitudeCheckBox.Checked;
            e.MaxFrequency = highFreqCheckBox.Checked ? 20000f : 5000f;

            float[] spectrumData = e.GetSpectrumData(64);
            spectrumAnalyzer.UpdateSpectrum(spectrumData);

            if (detachedSpectrumForm != null && !detachedSpectrumForm.IsDisposed)
            {
                detachedSpectrumForm.Analyzer.UpdateSpectrum(spectrumData);
            }
        }

        #endregion

        #region Event Handlers - Playlist Controls

        private void AddFilesButton_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                foreach (string filePath in openFileDialog.FileNames)
                {
                    playlist.Items.Add(new PlaylistItem(filePath));
                }
                UpdatePlaylistDisplay();
            }
        }

        private void AddFolderButton_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                string[] extensions = { "*.mp3", "*.wav", "*.wma", "*.aac", "*.flac", "*.m4a", "*.ogg", "*.opus" };
                int addedCount = 0;
                
                try
                {
                    foreach (string extension in extensions)
                    {
                        string[] files = Directory.GetFiles(folderBrowserDialog.SelectedPath, 
                            extension, SearchOption.AllDirectories);
                        
                        foreach (string file in files)
                        {
                            playlist.Items.Add(new PlaylistItem(file));
                            addedCount++;
                        }
                    }

                    UpdatePlaylistDisplay();
                    statusLabel.Text = $"Added {addedCount} file(s) from folder and subfolders";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error adding files from folder: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (playListBox.SelectedItems.Count == 0)
                return;

            List<int> indices = playListBox.SelectedIndices.Cast<int>().OrderByDescending(i => i).ToList();
            bool deletedCurrentTrack = false;
            
            foreach (int index in indices)
            {
                playlist.Items.RemoveAt(index);
                
                if (index == currentPlayIndex)
                {
                    deletedCurrentTrack = true;
                }
                else if (index < currentPlayIndex)
                {
                    currentPlayIndex--;
                }
            }

            UpdatePlaylistDisplay();
            
            // If we deleted the currently playing track, play the next one
            if (deletedCurrentTrack && isPlaying)
            {
                if (currentPlayIndex >= playlist.Items.Count)
                    currentPlayIndex = 0;
                
                if (playlist.Items.Count > 0)
                {
                    PlaySong(currentPlayIndex);
                }
                else
                {
                    StopPlayback();
                    currentPlayIndex = -1;
                }
            }
        }

        private void ShuffleButton_Click(object sender, EventArgs e)
        {
            if (playlist.Items.Count <= 1)
                return;

            for (int i = playlist.Items.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                PlaylistItem temp = playlist.Items[i];
                playlist.Items[i] = playlist.Items[j];
                playlist.Items[j] = temp;
            }

            UpdatePlaylistDisplay();
        }

        private void SortButton_Click(object sender, EventArgs e)
        {
            playlist.Items = playlist.Items.OrderBy(item => item.ToString()).ToList();
            UpdatePlaylistDisplay();
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to clear the entire playlist?", 
                "Confirm Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                playlist.Items.Clear();
                UpdatePlaylistDisplay();
                StopPlayback();
                currentPlayIndex = -1;
            }
        }

        private void ImportButton_Click(object sender, EventArgs e)
        {
            if (importFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string json = File.ReadAllText(importFileDialog.FileName);
                    PlaylistData imported = JsonConvert.DeserializeObject<PlaylistData>(json);
                    
                    if (imported != null)
                    {
                        playlist = imported;
                        currentPlayIndex = -1;
                        UpdatePlaylistDisplay();
                        statusLabel.Text = $"Imported {playlist.Items.Count} items";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error importing playlist: {ex.Message}", "Import Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ExportButton_Click(object sender, EventArgs e)
        {
            if (exportFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string json = JsonConvert.SerializeObject(playlist, Formatting.Indented);
                    File.WriteAllText(exportFileDialog.FileName, json);
                    statusLabel.Text = $"Exported {playlist.Items.Count} items";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error exporting playlist: {ex.Message}", "Export Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DocsLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(DocumentationUrl) { UseShellExecute = true });
                docsLinkLabel.LinkVisited = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to open the documentation in your browser.\n\n{DocumentationUrl}\n\n{ex.Message}",
                    "Open Documentation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void PlayListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Ignore programmatic selection changes to prevent reentrant calls
            if (isUpdatingSelection)
                return;

            if (playListBox.SelectedIndex >= 0 && (isPlaying || audioService.PlaybackState == NAudio.Wave.PlaybackState.Paused))
            {
                currentPlayIndex = playListBox.SelectedIndex;
                PlaySong(currentPlayIndex);
            }
        }

        #endregion

        #region Form Events

        private void Music_Player_Main_Form_Load(object sender, EventArgs e)
        {
            FitToWorkingArea();
            statusLabel.Text = $"Ready - {playlist.Items.Count} songs loaded";
        }

        /// <summary>
        /// Keeps the (DPI-scaled) startup size within the current screen so every control is visible on small displays.
        /// </summary>
        private void FitToWorkingArea()
        {
            System.Drawing.Rectangle area = Screen.FromControl(this).WorkingArea;
            if (Width <= area.Width && Height <= area.Height)
                return;

            MinimumSize = new System.Drawing.Size(Math.Min(MinimumSize.Width, area.Width), Math.Min(MinimumSize.Height, area.Height));
            Size = new System.Drawing.Size(Math.Min(Width, area.Width), Math.Min(Height, area.Height));
            Location = new System.Drawing.Point(area.Left + (area.Width - Width) / 2, area.Top + (area.Height - Height) / 2);
        }

        private void Music_Player_Main_Form_FormClosing(object sender, FormClosingEventArgs e)
        {
            updateTimer.Stop();

            if (detachedSpectrumForm != null && !detachedSpectrumForm.IsDisposed)
            {
                detachedSpectrumForm.Close();
                detachedSpectrumForm = null;
            }

            audioService?.Dispose();
            SavePlaylist();
        }

        private void LogFrequencyCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            SyncSettingsToDetachedForm();
        }

        private void LogAmplitudeCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            SyncSettingsToDetachedForm();
        }

        private void HighFreqCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            SyncSettingsToDetachedForm();
        }

        private void DetachSpectrumButton_Click(object sender, EventArgs e)
        {
            if (detachedSpectrumForm == null || detachedSpectrumForm.IsDisposed)
            {
                detachedSpectrumForm = new DetachedSpectrumForm();
                detachedSpectrumForm.Owner = null; // Keep independent of main form
                detachedSpectrumForm.TopMost = true; // Always on top
                detachedSpectrumForm.FormClosed += DetachedSpectrumForm_FormClosed;
                detachedSpectrumForm.SettingsChanged += DetachedSpectrumForm_SettingsChanged;
            }

            SyncSettingsToDetachedForm();

            if (!detachedSpectrumForm.Visible)
            {
                detachedSpectrumForm.Show(); // Show without owner for independence
            }
            else
            {
                detachedSpectrumForm.Activate();
            }

            if (isPlaying)
            {
                detachedSpectrumForm.Analyzer.Start();
            }
            else
            {
                detachedSpectrumForm.Analyzer.Stop();
            }
        }

        private void DetachedSpectrumForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (detachedSpectrumForm != null)
            {
                detachedSpectrumForm.SettingsChanged -= DetachedSpectrumForm_SettingsChanged;
                detachedSpectrumForm.FormClosed -= DetachedSpectrumForm_FormClosed;
                detachedSpectrumForm = null;
            }
        }

        private void DetachedSpectrumForm_SettingsChanged(object sender, EventArgs e)
        {
            if (isSyncingVisualizerSettings || detachedSpectrumForm == null || detachedSpectrumForm.IsDisposed)
            {
                return;
            }

            isSyncingVisualizerSettings = true;
            logFrequencyCheckBox.Checked = detachedSpectrumForm.UseLogFrequency;
            logAmplitudeCheckBox.Checked = detachedSpectrumForm.UseLogAmplitude;
            highFreqCheckBox.Checked = detachedSpectrumForm.UseHighFrequency;
            isSyncingVisualizerSettings = false;
        }

        private void SyncSettingsToDetachedForm()
        {
            if (isSyncingVisualizerSettings || detachedSpectrumForm == null || detachedSpectrumForm.IsDisposed)
            {
                return;
            }

            isSyncingVisualizerSettings = true;
            detachedSpectrumForm.UseLogFrequency = logFrequencyCheckBox.Checked;
            detachedSpectrumForm.UseLogAmplitude = logAmplitudeCheckBox.Checked;
            detachedSpectrumForm.UseHighFrequency = highFreqCheckBox.Checked;
            isSyncingVisualizerSettings = false;
        }

        #endregion
    }
}
