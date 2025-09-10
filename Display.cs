using System;

public class Display
{
    static void Main()
    {
        Playlist playList = new Playlist();
        playList.AddSong("Annie are you okay?", "Michael Jackson", 4.25);
        playList.DisplayAllSongs();
    }
    
}