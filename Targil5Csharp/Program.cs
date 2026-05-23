namespace Targil5Csharp
{
    interface IDownloadable //ממשק
    {
        void Download();
    }

    //מחלקת מדיה אייטם
    abstract class MediaItem
    {
        public string Title { get; set; }
        public int Duration { get; set; }

        public MediaItem(string title, int duration)
        {
            Title = title;
            Duration = duration;
        }

        public abstract void Play();
    }

    //מחלקת סרט
    class Movie : MediaItem, IDownloadable, IComparable<Movie>
    {
        public Movie(string title, int duration) : base(title, duration)
        {
        }

        public override void Play()
        {
            Console.WriteLine($"Playing movie: {Title}");
        }

        public void Download()
        {
            Console.WriteLine("Downloading movie file");
        }

        //מיון
        public int CompareTo(Movie other)
        {
            return this.Duration.CompareTo(other.Duration);
        }
    }

    //מחלקת שיר
    class Song : MediaItem, IDownloadable
    {
        public Song(string title, int duration)
            : base(title, duration)
        {
        }

        public override void Play()
        {
            Console.WriteLine($"Playing song: {Title}");
        }

        public void Download()
        {
            Console.WriteLine("Downloading song file");
        }
    }

    //מחלקת לייב
    class LiveStream : MediaItem
    {
        public LiveStream(string title, int duration) : base(title, duration)
        {
        }

        public override void Play()
        {
            Console.WriteLine($"Playing live stream: {Title}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            MediaItem[] mediaItems = {
                new Movie("Titanic", 195),
                new Song("Imagine", 4),
                new LiveStream("Live football match", 120) };

            Console.WriteLine("-- Playing media items --");

            foreach (MediaItem item in mediaItems)
            {
                item.Play();
            }
            Movie[] movies = {
                new Movie("The evil", 162),
                new Movie("Cinderella", 175),
                new Movie("Toy story", 81) };

            Array.Sort(movies);

            Console.WriteLine("\n-- Movies after sorting --");

            foreach (Movie movie in movies)
            {
                Console.WriteLine($"{movie.Title} - {movie.Duration} minutes");
            }
        }
    }
}