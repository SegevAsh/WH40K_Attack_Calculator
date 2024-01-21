using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DiceRoller
{
    // the class is static because there only needs to be one of it, ever.
    // There is no need to have instances of it. The class being static means
    // that to use it, other classes do not need to first create an instance;
    // they just use it.
    internal static class RandomNumberGenerator
    {
        // initialising the global variables
        // rawData needs to be global because it is used by multiple methods,
        // and it would make the code harder to understand if it was passed
        // between them as an argument every time. It will be used to store
        // the raw audio data as it is being recorded
        static byte[] rawData = new byte[0];
        // timer is global for the same reason as rawData. timer will be used
        // for the half second delay between beginning to record audio and
        // stopping recording audio.
        static System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        // waveIn is global for the same reason as timer and rawData. waveIn
        // is from the NAudio library, which is the library I am using to record
        // audio to be processed into random numbers. It represents the event
        // of when a new buffer of audio is ready to be processed; whenever a
        // new buffer is ready, waveIn is triggered, which triggers any methods
        // that it is later specified to trigger.
        static NAudio.Wave.WaveInEvent waveIn = new NAudio.Wave.WaveInEvent
        {
            DeviceNumber = 0, // indicates which microphone to use, doesn't
                              // matter if it's always 0 even if a user has
                              // multiple microphones plugged in to their
                              // computer as any one of them can pick up sound
                              // for processing.
            WaveFormat = new NAudio.Wave.WaveFormat(rate: 44100, bits: 16,
                channels: 1), // indicates what format the audio should be
                              // recorded in
            BufferMilliseconds = 20 // indicates how long the buffer should be
        };
        // randomNums is global for the same reason as waveIn, timer and
        // rawData. It is used to store the generated random numbers, before
        // they are given to any other algorithm.
        static int[] randomNums = new int[0];
        // rnd is global because there needs to be a method to generate
        // pseudo-random numbers in case there are not enough truly random
        // numbers generated yet, in order to generate pseudo-random numbers
        // in C# the same random number generator must be used for each random
        // number; a new one should not be initialised every time a new random
        // number is needed, otherwise it will not generate random numbers.
        // So, rnd cannot be defined in the function where it is used or
        // somewhere else and then passed to the function, as the same
        // generator must be kept and used throughout the time the program
        // is running, and if it was initialised and defined in the function
        // then a new one would be created each time, and the numbers wouldn't
        // be random at all.
        static Random rnd = new Random();
        // this method is called as soon as the program begins, to initialise
        // everything in this class.
        public static void Initialise()
        {
            // here, the method WaveIn_DataAvailable() is added to the list
            // of methods which are called when the DataAvailable event is
            // triggered in waveIn.
            waveIn.DataAvailable += WaveIn_DataAvailable;
            // this makes waveIn begin to record
            waveIn.StartRecording();

            // here the program initialises timer, setting the interval to be
            // every half second, and adding the method StartNewAudioData() to
            // the list of methods which are called when the Tick event in timer
            // is triggered, every time it goes past the interval.
            timer.Interval = 500;
            timer.Tick += new EventHandler(StartNewAudioData);
            timer.Start();
        }

        // this method is called every time the DataAvailable event in waveIn is
        // triggered, because it was added to the list of methods which are
        // called upon this event.
        static void WaveIn_DataAvailable(object sender, NAudio.Wave.WaveInEventArgs e)
        {
            // all the method does is append whatever is in the current buffer
            // (20 milliseconds of audio data) to rawData, so that rawData is
            // eventually filled with half a second of audio data.
            rawData = rawData.Concat(e.Buffer).ToArray();
            //System.Diagnostics.Debug.WriteLine(e.Buffer[(rnd.Next() % e.Buffer.Length)-1].ToString() + " " + e.Buffer.Length.ToString());
        }

        // this method is called every time the Tick event in timer is triggered;
        // every half second.
        static void StartNewAudioData(object sender, EventArgs e)
        {
            //System.Diagnostics.Debug.WriteLine("StartNewAudioData");
            // first, it tells the program to stop recording
            waveIn.StopRecording();
            // then, now that it is no longer recording, the recorded data can
            // be processed by the method ConvertAudioToRandomNumbers.
            //ConvertAudioToRandomNumbers();
            //// after ConvertAudioToRandomNumbers has finished, check if there
            //// are enough random numbers stored and ready for use. If there
            //// are, then don't start recording again
            //if (randomNums.Length < 2000)
            //{
            //    // if there aren't yet enough random numbers stored,
            //    // then do start recording.
            //    waveIn.StartRecording();
            //}
        }

        // this method is used to convert rawData, the half-second of
        // audio that was just recorded, into useful random numbers between
        // 1-6 inclusive.
        static void ConvertAudioToRandomNumbers()
        {
            // this variables is local because it is not needed anywhere
            // else, and it improves the readability and maintainability
            // of the program to have as many variables as possible be local.

            // this is a 64 bit integer which will hold the 8 concatenated
            // bytes from rawData
            long num = 0;
            // the loop will only run if rawData has 8 bytes left to use.
            while (rawData.Length >= 8)
            {
                // this loop will iterate 8 times, once per byte in rawData to be
                // concatenated. The reason why it loops from 1 to < 9 instead of
                // 0 to < 8 is below.
                for (int byteCounter = 0; byteCounter < 8; byteCounter++)
                {
                    // here the program adds each individual byte to num. However,
                    // it does this by multiplying each byte by 256^byteCounter.
                    // This is because each byte should be 8 bits infront of the
                    // next byte in order to concatenate them together; each byte
                    // needs to be 256 times bigger than the last. So, this is achieved
                    // by this algorithm.
                    num += Convert.ToInt64(Math.Pow(256, byteCounter)) * 
                        Convert.ToInt64(rawData[rawData.Length - 1]);
                    // this essentially deletes the last element in rawData; the last
                    // byte. It tells the computer to just skip the last 1 element,
                    // effectively deleting it.
                    rawData = rawData.Skip(1).ToArray();
                }
                // this checks to ensure that num is not 0
                if (num == 0)
                {
                    // and then skips this number if it does equal 0 (continue means go
                    // to next iteration; skip the other code.) This is done because in
                    // an almost completely silent room, there are many strings of 8 bytes
                    // or more which are all just 0, which would lead to most random numbers
                    // being generated (in a silent room) being 1, because all that happens
                    // to num is multiplication and then adding by 1.
                    continue;
                }
                // this will cause an integer overflow for almost all values of num (other
                // than 1). The reason an integer overflow is necessary is because, in C#,
                // integer overflows cause a wraparound of the number; essentially, it goes
                // from being the largest possible number to the smallest possible number. This
                // helps by removing any of the factors (numbers which multiply together to
                // create the original number) of the original num from the concatenated bytes.
                // This large number here is also prime, meaning it doesn't introduce any new
                // factors of its own. Factors are important here because just later, the
                // number is modded by 6. As well as this, multiplication by such a large,
                // prime number and then having an integer overflow magnifies any small
                // difference in two lists of concatenated bytes, so even if the sound in the
                // room stays mostly the same, even in almost complete silence, random numbers
                // can be generated.
                num = num * 9181531581341931811;
                // here the number is modded by 6 to make it a number between 0 and 5 inclusive,
                // and 1 is added to it to make it between 1 and 6 inclusive; to make it random.
                num = (num % 6) + 1;
                // finally once the number has finished being processed, it can be turned into
                // a regular C# integer, a 32 bit integer, and added to random numbers. It can
                // be placed in a smaller data type because it is now between 1 and 6 inclusive.
                randomNums.Append(Convert.ToInt32(num));
            }
        }

        // this method provides a random number from the list to any component which requests
        // one.
        public static int RandomNumber()
        {
            // first it checks if there are any random numbers left to give
            if (randomNums.Length == 0)
            {
                // if not, then it should fall back on the built-in pseudo-random number
                // generator, because there still needs to be a atleast somewhat random number
                // provided; if no number is provided, the algorithm which needs one would break.
                // there is no need for an else statement here because the method is exited the
                // moment the return is called, so the below code will not be run if the program
                // gets into this if statement.
                return rnd.Next(1, 7);
            }
            // if there are random numbers left to give, then take one off the end of randomNums
            int num = randomNums[randomNums.Length - 1];
            // then delete it from randomNums so it isn't used again
            randomNums = randomNums.Skip(1).ToArray();
            // and return it to the component which asked for it.
            return num;
        }
    }
}
