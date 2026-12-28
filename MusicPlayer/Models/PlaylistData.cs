using System;
using System.Collections.Generic;

namespace MusicPlayer.Models
{
    /// <summary>
    /// Represents the playlist data structure for JSON serialization
    /// </summary>
    public class PlaylistData
    {
        public List<PlaylistItem> Items { get; set; }
        public int LastPlayedIndex { get; set; }
        public DateTime LastModified { get; set; }

        public PlaylistData()
        {
            Items = new List<PlaylistItem>();
            LastPlayedIndex = 0;
            LastModified = DateTime.Now;
        }
    }

    /// <summary>
    /// Represents a single item in the playlist
    /// </summary>
    public class PlaylistItem
    {
        public string FilePath { get; set; }
        public string Title { get; set; }
        public string Artist { get; set; }
        public double Duration { get; set; }

        public PlaylistItem()
        {
        }

        public PlaylistItem(string filePath)
        {
            FilePath = filePath;
            Title = System.IO.Path.GetFileNameWithoutExtension(filePath);
            Artist = "Unknown";
            Duration = 0;
        }

        public override string ToString()
        {
            return FilePath;
        }
    }
}
