using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiceRoller
{
    // the class is static because there only needs to be one of it, ever. There is no need to have instances of it. The class being static means that to use it, other classes do not need to first create an instance;
    //they just use it.
    internal static class RandomNumberGenerator
    {
        // initialising the global variables
        // rawData needs to be global because it is used by multiple methods, and it would make the code harder to understand if it was passed between them as an argument every time. It will be used to store the raw
        //audio data as it is being recorded
        static byte[] rawData = new byte[0];
        // timer is global for the same reason as rawData. timer will be used for the half second delay between beginning to record audio and stopping recording audio.
        static System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        // waveIn is global for the same reason as timer and rawData. waveIn is from the NAudio library, which is the library I am using to record audio to be processed into random numbers. It represents the event of when
        //a new buffer of audio is ready to be processed; whenever a new buffer is ready, waveIn is triggered, which triggers any methods that it is later specified to trigger.
        static NAudio.Wave.WaveInEvent waveIn = new NAudio.Wave.WaveInEvent
        {
            DeviceNumber = 0, // indicates which microphone to use
            WaveFormat = new NAudio.Wave.WaveFormat(rate: 44100, bits: 16, channels: 1), // indicates what format the audio should be recorded in
            BufferMilliseconds = 20 // indicates how long the buffer should be
        };
        // randomNums is global for the same reason as waveIn, timer and rawData. It is used to store the generated random numbers, before they are given to any other algorithm.
        static int[] randomNums = new int[0];
        // this method is called as soon as the program begins, to initialise everything in this class.
        public static void Initialise()
        {
            // here, the method WaveIn_DataAvailable() is added to the list of methods which are called when the DataAvailable event is triggered in waveIn.
            waveIn.DataAvailable += WaveIn_DataAvailable;
            // this makes waveIn begin to record
            waveIn.StartRecording();

            // here the program initialises timer, setting the interval to be every half second, and adding the method StartNewAudioData() to the list of methods which are called when the Tick event in timer is
            //triggered, every time it goes past the interval.
            timer.Interval = 500;
            timer.Tick += new EventHandler(StartNewAudioData);
        }

        // this method is called every time the Tick event in timer is triggered; every half second.
        static void StartNewAudioData(object sender, EventArgs e)
        {
            // first, it tells the program to stop recording
            waveIn.StopRecording();
            // then, now that it is no longer recording, the recorded data can be processed by the method ConvertAudioToRandomNumbers.
            ConvertAudioToRandomNumbers();
            // after ConvertAudioToRandomNumbers has finished, check if there are enough random numbers stored and ready for use. If there are, then don't start recording again
            if (randomNums.Length < 2000)
            {
                // if there aren't yet enough random numbers stored, then do start recording.
                waveIn.StartRecording();
            }
        }

        // this method is used to convert rawData, the half-second of audio that was just recorded, into useful random numbers between 1-6 inclusive.
        static void ConvertAudioToRandomNumbers()
        {
            // this variables is local because it is not needed anywhere else, and it improves the readability and maintainability of the program to have as many variables as possible be local.
            // this is a 64 bit integer which will hold the 8 concatenated bytes from rawData
            long num = 0;
            // the loop will only run if rawData has 8 bytes left to use.
            while (rawData.Length >= 8)
            {
                // this loop will iterate 8 times, once per byte in rawData to be concatenated
                for (int byteCounter = 0; byteCounter < 8; byteCounter++)
                {
                    // here the program adds the bytes to num. However, it does this in a weighted manner, the first byte is multi
                    num += (byteCounter + 1) * Convert.ToInt64(rawData[rawData.Length - 1]);
                    rawData = rawData.Skip(1).ToArray();
                }
                if (num == 0)
                {
                    continue;
                }
                num = num * 9181531581341931811;
                num = (num % 6) + 1;
                randomNums.Append(Convert.ToInt32(num));
            }
        }

        public static int RandomNumber()
        {
            if (randomNums.Length == 0)
            {
                Random rnd = new Random();
                return rnd.Next(1, 7);
            }
            int num = randomNums[randomNums.Length - 1];
            randomNums = randomNums.Skip(1).ToArray();
            return num;
        }

        static void WaveIn_DataAvailable(object sender, NAudio.Wave.WaveInEventArgs e)
        {
            rawData = rawData.Concat(e.Buffer).ToArray();
        }
    }
}
