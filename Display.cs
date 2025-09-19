using System;

public class Display
{

    static void Main()
    {

        Playlist playList = new Playlist();
        playList.AddSong("Annie are you okay?", "Michael Jackson", 4.25);
        playList.AddSong("Billie Jean", "Michael Jackson", 4.54);
        playList.AddSong("Smooth Criminal", "Michael Jackson", 4.17);
        playList.AddSong("Black or White", "Michael Jackson", 3.22);
        playList.DisplayAllSongs();
        playList.InsertionSortByTitle();

    }
        static void DisplayBubleSort()
        {
            Console.WriteLine("\nBUBBLE SORT BY TITLE\n");
            Playlist bubbleSort = new Playlist();

            bubbleSort.BubbleSortByTitle();

            bubbleSort.AddSong("Annie are you okay?", "Michael Jackson", 4.25);
            bubbleSort.AddSong("Billie Jean", "Michael Jackson", 4.54);
            bubbleSort.AddSong("Smooth Criminal", "Michael Jackson", 4.17);
            bubbleSort.AddSong("Black or White", "Michael Jackson", 3.22);

        }
    
}