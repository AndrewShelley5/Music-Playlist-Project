
using System.Reflection;
using System.Security.Cryptography.X509Certificates;

public class Playlist
{
    public Song Current { get; set; }
    public bool Shufle { get; set; } = false;



    public void AddSong(string title, string artist, double duration)
    {
        Song songToAdd = new Song(title, artist, duration);


        if (Current == null)
        {
            Current = new Song(title, artist, duration);
            return;
        }

        Song temp = Current;
        while (temp.Next != null)
        {
            temp = temp.Next;
        }

        temp.Next = songToAdd;
        songToAdd.Previous = temp;

    }

    public void PlayNext()
    {
        Console.WriteLine("Now Playing");

        if (Current.Next != null)
        {

            DisplayCurrentSong();
            return;
        }
        DisplayCurrentSong(Current.Next);
        Current = Current.Next;
    }

    public void PlayPrevious()
    {
        Console.WriteLine("Now Playing");

        if (Current.Previous == null)
        {
            DisplayCurrentSong();
            return;
        }
        DisplayCurrentSong(Current.Previous);
        Current = Current.Previous;
    }

    public void DisplayCurrentSong()
    {
        DisplayCurrentSong(Current);
    }

    public void DisplayCurrentSong(Song currentSong)
    {
        if (currentSong == null)
        {
            Console.WriteLine("No song to display.");
            return;
        }
        Console.WriteLine(currentSong.Title);
        Console.WriteLine(currentSong.Artist);
        Console.WriteLine(currentSong.Duration);
    }

    public void DisplayAllSongs()
    {
        Song temp = Current;
        while (temp != null)
        {
            DisplayCurrentSong(temp);
            temp = temp.Next;
        }
    }

    public void InsertionSortByTitle()
    {

    }
    public void SelectionSortByTitle()
    {

    }
    public void BubbleSortByTitle()
    {
        List<Song> BubleSortedList = new List<Song>();
        if (Current == null) return;
        if (Current != null)
        {
            char firstChar = Current.Title[0];
            if (firstChar < Current.Previous.Title[0])
            {
                BubleSortedList.Add(Current);
                Current = Current.Next;
            }
            
            
        }
    }
    
}

public class Song
{
    public string Title { get; set; }
    public string Artist { get; set; }
    public double Duration { get; set; }
    public Song Next { get; set; }
    public Song Previous { get; set; }

    public Song() { }

    public Song(string title, string artist, double duration)
    {
        Title = title;
        Artist = artist;
        Duration = duration;
    }
}
