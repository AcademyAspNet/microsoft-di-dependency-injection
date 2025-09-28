using Microsoft.Extensions.DependencyInjection;

namespace DependencyInjectionMicrosoftDi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            IServiceCollection serviceCollection = new ServiceCollection();
            serviceCollection.AddScoped<Event>();
            serviceCollection.AddScoped<IMusicGenre, RockMusic>();
            serviceCollection.AddScoped<MusicPlayer>();

            IServiceProvider serviceProvider = serviceCollection.BuildServiceProvider();

            Event _event = serviceProvider.GetRequiredService<Event>();
            _event.Start();
        }
    }

    interface IMusicGenre
    {
        string GetName();
    }

    class ClassicalMusic : IMusicGenre
    {
        public string GetName()
        {
            return "Классическая музыка";
        }
    }

    class RockMusic : IMusicGenre
    {
        public string GetName()
        {
            return "Рок";
        }
    }

    class MusicPlayer
    {
        private readonly IMusicGenre _musicGenre;

        public MusicPlayer(IMusicGenre musicGenre)
        {
            _musicGenre = musicGenre;
        }

        public void PlayMusic()
        {
            Console.WriteLine($"Играем \"{_musicGenre.GetName()}\"");
        }
    }

    class Event
    {
        private readonly MusicPlayer _musicPlayer;
        private readonly IMusicGenre _musicGenre;

        public Event(MusicPlayer musicPlayer, IMusicGenre musicGenre)
        {
            _musicPlayer = musicPlayer;
            _musicGenre = musicGenre;
        }

        public void Start()
        {
            Console.WriteLine($"Сейчас будет играть следующая музыка: {_musicGenre.GetName()}...");
            _musicPlayer.PlayMusic();
        }
    }
}
