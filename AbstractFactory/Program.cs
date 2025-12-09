using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactory
{
    internal class FilmDistributionSystem
    {
        abstract class AudioTrack
        {
            public abstract string GetDescription();
        }

        abstract class SubtitleTrack
        {
            public abstract string GetDescription();
        }

        class RussianAudioTrack : AudioTrack
        {
            public override string GetDescription() => "Аудиодорожка: Русский";
        }

        class RussianSubtitleTrack : SubtitleTrack
        {
            public override string GetDescription() => "Субтитры: Русский";
        }

        class EnglishAudioTrack : AudioTrack
        {
            public override string GetDescription() => "Audio Track: English";
        }

        class EnglishSubtitleTrack : SubtitleTrack
        {
            public override string GetDescription() => "Subtitles: English";
        }

        abstract class LocalizationFactory
        {
            public abstract AudioTrack CreateAudio();
            public abstract SubtitleTrack CreateSubtitles();
        }

        class RussianLocalizationFactory : LocalizationFactory
        {
            public override AudioTrack CreateAudio() => new RussianAudioTrack();
            public override SubtitleTrack CreateSubtitles() => new RussianSubtitleTrack();
        }

        class EnglishLocalizationFactory : LocalizationFactory
        {
            public override AudioTrack CreateAudio() => new EnglishAudioTrack();
            public override SubtitleTrack CreateSubtitles() => new EnglishSubtitleTrack();
        }

        class MovieContent
        {
            private AudioTrack audio;
            private SubtitleTrack subtitles;

            public MovieContent(LocalizationFactory factory)
            {
                audio = factory.CreateAudio();
                subtitles = factory.CreateSubtitles();
            }

            public void DisplayContentInfo()
            {
                Console.WriteLine(audio.GetDescription());
                Console.WriteLine(subtitles.GetDescription());
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Добро пожаловать в систему 'Кинопрокат'!");
            Console.WriteLine("Выберите язык: 1 - Русский, 2 - Английский");

            string userChoice = Console.ReadLine();
            LocalizationFactory selectedFactory;

            if (userChoice == "1")
                selectedFactory = new RussianLocalizationFactory();
            else if (userChoice == "2")
                selectedFactory = new EnglishLocalizationFactory();
            else
            {
                Console.WriteLine("Неверный ввод!");
                return;
            }

            MovieContent movie = new MovieContent(selectedFactory);

            Console.WriteLine("\nВаш фильм готов!");
            movie.DisplayContentInfo();
            Console.ReadLine();
        }
    }
}
