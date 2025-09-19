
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
        List<Song> InsertionSortedList = new List<Song>();
        for (int i = 1; i < InsertionSortedList.Count; i++)
        {
            var key = InsertionSortedList[i];
            int j = i - 1;

            while (j >= 0 && InsertionSortedList[j].Title[0] > key.Title[0])
            {
                InsertionSortedList[j + 1] = InsertionSortedList[j];
                j = j - 1;
            }
            InsertionSortedList[j + 1] = key;
        }
    }
    public void SelectionSortByTitle()
    {
        List<Song> SelectionSortedList = new List<Song>();
        int n = SelectionSortedList.Count;
        for (int i = 0; i < n - 1; i++)
        {
            int minIndex = i;
            for (int j = i + 1; j < n; j++)
            {
                char firstCharA = SelectionSortedList[j].Title[0];
                char firstCharB = SelectionSortedList[minIndex].Title[0];
                if (firstCharA < firstCharB)
                {
                    minIndex = j;
                }
            }
            var temp = SelectionSortedList[minIndex];
            SelectionSortedList[minIndex] = SelectionSortedList[i];
            SelectionSortedList[i] = temp;
        }
    }
    public void BubbleSortByTitle()
    {
        List<Song> BubleSortedList = new List<Song>();
        for (int i = 0; i < BubleSortedList.Count - 1; i++)
        {
            for (int j = 0; j < BubleSortedList.Count - i - 1; j++)
            {
                char firstCharA = BubleSortedList[j].Title[0];
                char firstCharB = BubleSortedList[j + 1].Title[0];
                if (firstCharA > firstCharB)
                {
                    var temp = BubleSortedList[j];
                    BubleSortedList[j] = BubleSortedList[j + 1];
                    BubleSortedList[j + 1] = temp;
                }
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
