using NAudio.Wave.SampleProviders;
using NAudio.Wave;

namespace _14_1_NuGetPackages
{
    /// <summary>
    /// Demonstrates using the NAudio NuGet package to generate sound.
    /// NAudio plays sound through Windows, so this project targets Windows
    /// (net10.0-windows in the .csproj) and only runs there.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Program entry point
        /// </summary>
        static void Main()
        {
            //A NuGet package is a library of code someone else wrote, added to our project
            //with "dotnet add package NAudio" (or Manage NuGet Packages in Visual Studio).
            //It shows up as a PackageReference in the .csproj file, and its classes are
            //available once we add its namespaces with using (see the top of this file).

            //Both methods below play the same one-second tone; they are just written two ways
            Console.WriteLine("Playing a 500 Hz tone with a using block...");
            Play();

            Console.WriteLine("Playing it again without a using block...");
            Play2();

            Console.WriteLine("Done!");
        }

        /// <summary>
        /// Plays a one-second 500 Hz sine wave. The using block disposes of the WaveOut
        /// (and releases the sound device) when it ends.
        /// </summary>
        public static void Play()
        {
            var oneSecondTone = new SignalGenerator()
            {
                Gain = 0.2,
                Frequency = 500,
                Type = SignalGeneratorType.Sin
            }
            .Take(TimeSpan.FromSeconds(1));
            using (var wo = new WaveOut())
            {
                wo.Init(oneSecondTone);
                wo.Play();
                while (wo.PlaybackState == PlaybackState.Playing)
                {
                    Thread.Sleep(500);
                }
            }
        }

        /// <summary>
        /// Plays the same tone, one step at a time: create the signal, take one second
        /// of it, then play it
        /// </summary>
        public static void Play2()
        {
            SignalGenerator sg = new SignalGenerator()
            {
                Gain = 0.2,
                Frequency = 500,
                Type = SignalGeneratorType.Sin
            };

            ISampleProvider sampleProvider = sg.Take(TimeSpan.FromSeconds(1));

            //WaveOut sends audio to the sound card. Without a using block, we call Dispose ourselves.
            //If Init or Play threw an exception first, Dispose would never be called: that is
            //why the using block in Play is the better way
            WaveOut wo = new WaveOut();
            wo.Init(sampleProvider);
            wo.Play();
            while (wo.PlaybackState == PlaybackState.Playing)
            {
                Thread.Sleep(500);
            }

            wo.Dispose();
        }
    }
}