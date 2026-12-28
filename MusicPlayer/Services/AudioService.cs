using System;
using NAudio.Wave;

namespace MusicPlayer.Services
{
    /// <summary>
    /// Modern audio service using NAudio for playback and spectrum analysis
    /// </summary>
    public class AudioService : IDisposable
    {
        private IWavePlayer waveOut;
        private AudioFileReader audioFileReader;
        private readonly SampleAggregator sampleAggregator;
        private float volume = 1.0f;
        private bool isDisposed;

        public event EventHandler PlaybackStopped;
        public event EventHandler<FftEventArgs> FftCalculated;

        public AudioService()
        {
            sampleAggregator = new SampleAggregator(2048);
            sampleAggregator.FftCalculated += (s, e) => FftCalculated?.Invoke(this, e);
        }

        /// <summary>
        /// Gets the current playback state
        /// </summary>
        public NAudio.Wave.PlaybackState PlaybackState => waveOut?.PlaybackState ?? NAudio.Wave.PlaybackState.Stopped;

        /// <summary>
        /// Gets or sets the current position in seconds
        /// </summary>
        public double CurrentPosition
        {
            get => audioFileReader?.CurrentTime.TotalSeconds ?? 0;
            set
            {
                if (audioFileReader != null && value >= 0 && value <= TotalDuration)
                {
                    audioFileReader.CurrentTime = TimeSpan.FromSeconds(value);
                }
            }
        }

        /// <summary>
        /// Gets the total duration in seconds
        /// </summary>
        public double TotalDuration => audioFileReader?.TotalTime.TotalSeconds ?? 0;

        /// <summary>
        /// Gets or sets the volume (0.0 to 1.0)
        /// </summary>
        public float Volume
        {
            get => volume;
            set
            {
                volume = Math.Max(0f, Math.Min(1f, value));
                if (audioFileReader != null)
                {
                    audioFileReader.Volume = volume;
                }
            }
        }

        /// <summary>
        /// Loads and plays an audio file
        /// </summary>
        public void Play(string filePath)
        {
            Stop();

            try
            {
                audioFileReader = new AudioFileReader(filePath);
                audioFileReader.Volume = volume;
                
                // Create a custom sample provider that captures samples for FFT
                var sampleProvider = new SampleCapturingProvider(audioFileReader, sampleAggregator);
                
                waveOut = new WaveOut();
                waveOut.PlaybackStopped += WaveOut_PlaybackStopped;
                waveOut.Init(sampleProvider);
                waveOut.Play();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error playing file: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Pauses playback
        /// </summary>
        public void Pause()
        {
            waveOut?.Pause();
        }

        /// <summary>
        /// Resumes playback
        /// </summary>
        public void Resume()
        {
            waveOut?.Play();
        }

        /// <summary>
        /// Stops playback
        /// </summary>
        public void Stop()
        {
            if (waveOut != null)
            {
                waveOut.PlaybackStopped -= WaveOut_PlaybackStopped;
                waveOut.Stop();
                waveOut.Dispose();
                waveOut = null;
            }

            if (audioFileReader != null)
            {
                audioFileReader.Dispose();
                audioFileReader = null;
            }
        }

        private void WaveOut_PlaybackStopped(object sender, StoppedEventArgs e)
        {
            PlaybackStopped?.Invoke(this, EventArgs.Empty);
        }

        public void Dispose()
        {
            if (!isDisposed)
            {
                Stop();
                isDisposed = true;
            }
        }
    }

    /// <summary>
    /// Sample provider that captures audio samples for FFT analysis
    /// </summary>
    public class SampleCapturingProvider : ISampleProvider
    {
        private readonly ISampleProvider source;
        private readonly SampleAggregator sampleAggregator;

        public SampleCapturingProvider(ISampleProvider source, SampleAggregator sampleAggregator)
        {
            this.source = source;
            this.sampleAggregator = sampleAggregator;
        }

        public WaveFormat WaveFormat => source.WaveFormat;

        public int Read(Span<float> buffer)
        {
            int samplesRead = source.Read(buffer);

            for (int i = 0; i < samplesRead; i++)
            {
                sampleAggregator.Add(buffer[i]);
            }

            return samplesRead;
        }
    }

    /// <summary>
    /// Aggregates samples for FFT analysis with optimized processing
    /// </summary>
    public class SampleAggregator
    {
        private readonly int fftLength;
        private readonly Complex[] fftBuffer;
        private readonly float[] windowFunction;
        private readonly float[] inputBuffer;
        private readonly int[] bitReversalTable;
        private readonly Complex[] twiddleFactors;
        private readonly FftEventArgs fftArgs;
        private readonly float[] smoothedSpectrum;
        private readonly float[] peakSpectrum;
        private int inputPos;
        private readonly int logN;

        public event EventHandler<FftEventArgs> FftCalculated;

        public SampleAggregator(int fftLength = 2048)
        {
            if (!IsPowerOfTwo(fftLength))
            {
                throw new ArgumentException("FFT length must be a power of 2");
            }

            this.fftLength = fftLength;
            logN = (int)Math.Log(fftLength, 2);
            
            fftBuffer = new Complex[fftLength];
            inputBuffer = new float[fftLength];
            smoothedSpectrum = new float[fftLength / 2];
            peakSpectrum = new float[fftLength / 2];
            fftArgs = new FftEventArgs(fftBuffer, smoothedSpectrum, peakSpectrum);
            
            // Pre-compute Hanning window function
            windowFunction = new float[fftLength];
            for (int i = 0; i < fftLength; i++)
            {
                windowFunction[i] = 0.5f * (1f - (float)Math.Cos(2.0 * Math.PI * i / (fftLength - 1)));
            }
            
            // Pre-compute bit reversal table
            bitReversalTable = new int[fftLength];
            for (int i = 0; i < fftLength; i++)
            {
                bitReversalTable[i] = ReverseBits(i, logN);
            }
            
            // Pre-compute twiddle factors
            twiddleFactors = new Complex[fftLength / 2];
            for (int i = 0; i < fftLength / 2; i++)
            {
                double angle = -2.0 * Math.PI * i / fftLength;
                twiddleFactors[i] = new Complex
                {
                    X = (float)Math.Cos(angle),
                    Y = (float)Math.Sin(angle)
                };
            }
        }

        private bool IsPowerOfTwo(int x)
        {
            return x > 0 && (x & (x - 1)) == 0;
        }

        private int ReverseBits(int n, int bits)
        {
            int reversed = 0;
            for (int i = 0; i < bits; i++)
            {
                reversed = (reversed << 1) | (n & 1);
                n >>= 1;
            }
            return reversed;
        }

        public void Add(float value)
        {
            inputBuffer[inputPos] = value;
            inputPos++;

            if (inputPos >= fftLength)
            {
                inputPos = 0;
                ProcessFFT();
                FftCalculated?.Invoke(this, fftArgs);
            }
        }

        private void ProcessFFT()
        {
            // Apply window function and copy to FFT buffer with bit-reversal
            for (int i = 0; i < fftLength; i++)
            {
                int j = bitReversalTable[i];
                fftBuffer[j].X = inputBuffer[i] * windowFunction[i];
                fftBuffer[j].Y = 0;
            }

            // Cooley-Tukey radix-2 decimation-in-time FFT
            for (int stage = 1; stage <= logN; stage++)
            {
                int m = 1 << stage;           // Butterfly group size
                int mHalf = m >> 1;           // Half butterfly group size
                int tableFactor = fftLength / m;

                for (int k = 0; k < fftLength; k += m)
                {
                    for (int j = 0; j < mHalf; j++)
                    {
                        int evenIndex = k + j;
                        int oddIndex = evenIndex + mHalf;
                        
                        Complex twiddle = twiddleFactors[j * tableFactor];
                        Complex odd = fftBuffer[oddIndex];
                        
                        // Complex multiplication: twiddle * odd
                        Complex t = new Complex
                        {
                            X = twiddle.X * odd.X - twiddle.Y * odd.Y,
                            Y = twiddle.X * odd.Y + twiddle.Y * odd.X
                        };

                        Complex even = fftBuffer[evenIndex];
                        
                        // Butterfly operation
                        fftBuffer[evenIndex].X = even.X + t.X;
                        fftBuffer[evenIndex].Y = even.Y + t.Y;
                        fftBuffer[oddIndex].X = even.X - t.X;
                        fftBuffer[oddIndex].Y = even.Y - t.Y;
                    }
                }
            }

            // Calculate magnitude spectrum with smoothing and peak hold
            int halfLength = fftLength / 2;
            for (int i = 0; i < halfLength; i++)
            {
                float magnitude = (float)Math.Sqrt(
                    fftBuffer[i].X * fftBuffer[i].X + 
                    fftBuffer[i].Y * fftBuffer[i].Y) / fftLength;
                
                // Smooth the spectrum (exponential moving average)
                smoothedSpectrum[i] = smoothedSpectrum[i] * 0.7f + magnitude * 0.3f;
                
                // Peak hold with decay
                if (magnitude > peakSpectrum[i])
                {
                    peakSpectrum[i] = magnitude;
                }
                else
                {
                    peakSpectrum[i] *= 0.95f; // Slow decay
                }
            }
            
            fftArgs.Result = fftBuffer;
            fftArgs.SmoothedSpectrum = smoothedSpectrum;
            fftArgs.PeakSpectrum = peakSpectrum;
        }
    }

    /// <summary>
    /// Simple complex number structure for FFT
    /// </summary>
    public struct Complex
    {
        public float X;
        public float Y;
    }

    /// <summary>
    /// Event args for FFT calculations with smoothed spectrum data
    /// </summary>
    public class FftEventArgs : EventArgs
    {
        public Complex[] Result { get; set; }
        public float[] SmoothedSpectrum { get; set; }
        public float[] PeakSpectrum { get; set; }
        public bool UseLogFrequency { get; set; }
        public bool UseLogAmplitude { get; set; }
        public float MaxFrequency { get; set; }

        public FftEventArgs(Complex[] result, float[] smoothed = null, float[] peaks = null)
        {
            Result = result;
            SmoothedSpectrum = smoothed;
            PeakSpectrum = peaks;
            UseLogFrequency = true;
            UseLogAmplitude = true;
            MaxFrequency = 20000f;
        }

        /// <summary>
        /// Gets spectrum data normalized to 0-1 range with configurable frequency and amplitude scaling
        /// Uses pre-computed smoothed spectrum for better visualization
        /// </summary>
        public float[] GetSpectrumData(int barCount = 64)
        {
            float[] spectrum = new float[barCount];
            
            if (SmoothedSpectrum == null || SmoothedSpectrum.Length == 0)
                return spectrum;
                
            int fftSize = SmoothedSpectrum.Length;
            
            // Calculate the frequency per FFT bin (assuming 44.1 kHz sample rate)
            float sampleRate = 44100f;
            float frequencyPerBin = sampleRate / (fftSize * 2);
            
            // Calculate the maximum bin index based on MaxFrequency
            int maxBinIndex = (int)(MaxFrequency / frequencyPerBin);
            maxBinIndex = Math.Min(maxBinIndex, fftSize);
            
            for (int i = 0; i < barCount; i++)
            {
                int startIndex, endIndex;
                
                if (UseLogFrequency)
                {
                    // Logarithmic frequency distribution
                    double minFreq = 1.0;
                    double maxFreq = maxBinIndex;
                    double logMin = Math.Log10(minFreq);
                    double logMax = Math.Log10(maxFreq);
                    
                    double startLog = logMin + (logMax - logMin) * i / barCount;
                    double endLog = logMin + (logMax - logMin) * (i + 1) / barCount;
                    
                    startIndex = (int)Math.Pow(10, startLog);
                    endIndex = (int)Math.Pow(10, endLog);
                    
                    startIndex = Math.Max(0, Math.Min(startIndex, maxBinIndex - 1));
                    endIndex = Math.Max(startIndex + 1, Math.Min(endIndex, maxBinIndex));
                }
                else
                {
                    // Linear frequency distribution
                    startIndex = i * maxBinIndex / barCount;
                    endIndex = (i + 1) * maxBinIndex / barCount;
                    
                    startIndex = Math.Max(0, Math.Min(startIndex, maxBinIndex - 1));
                    endIndex = Math.Max(startIndex + 1, Math.Min(endIndex, maxBinIndex));
                }

                float sum = 0;
                int count = 0;
                
                for (int j = startIndex; j < endIndex && j < fftSize; j++)
                {
                    sum += SmoothedSpectrum[j];
                    count++;
                }
                
                if (count > 0)
                {
                    float average = sum / count;
                    
                    if (UseLogAmplitude)
                    {
                        // Apply dB-like logarithmic scaling for more natural response
                        float scaled = (float)(Math.Log10(1 + average * 100) / 2.0);
                        spectrum[i] = Math.Min(1.0f, Math.Max(0f, scaled * 5.0f));
                    }
                    else
                    {
                        // Linear amplitude scaling
                        spectrum[i] = Math.Min(1.0f, Math.Max(0f, average * 50.0f));
                    }
                }
            }

            return spectrum;
        }
        
        /// <summary>
        /// Gets peak spectrum data for peak indicator visualization
        /// </summary>
        public float[] GetPeakData(int barCount = 64)
        {
            float[] peaks = new float[barCount];
            
            if (PeakSpectrum == null || PeakSpectrum.Length == 0)
                return peaks;
                
            int fftSize = PeakSpectrum.Length;
            
            for (int i = 0; i < barCount; i++)
            {
                int startIndex, endIndex;
                
                if (UseLogFrequency)
                {
                    // Logarithmic frequency distribution
                    double minFreq = 1.0;
                    double maxFreq = fftSize;
                    double logMin = Math.Log10(minFreq);
                    double logMax = Math.Log10(maxFreq);
                    
                    double startLog = logMin + (logMax - logMin) * i / barCount;
                    double endLog = logMin + (logMax - logMin) * (i + 1) / barCount;
                    
                    startIndex = (int)Math.Pow(10, startLog);
                    endIndex = (int)Math.Pow(10, endLog);
                    
                    startIndex = Math.Max(0, Math.Min(startIndex, fftSize - 1));
                    endIndex = Math.Max(startIndex + 1, Math.Min(endIndex, fftSize));
                }
                else
                {
                    // Linear frequency distribution
                    startIndex = i * fftSize / barCount;
                    endIndex = (i + 1) * fftSize / barCount;
                    
                    startIndex = Math.Max(0, Math.Min(startIndex, fftSize - 1));
                    endIndex = Math.Max(startIndex + 1, Math.Min(endIndex, fftSize));
                }

                float maxVal = 0;
                for (int j = startIndex; j < endIndex && j < fftSize; j++)
                {
                    if (PeakSpectrum[j] > maxVal)
                        maxVal = PeakSpectrum[j];
                }
                
                if (UseLogAmplitude)
                {
                    // Apply dB-like logarithmic scaling
                    float scaled = (float)(Math.Log10(1 + maxVal * 100) / 2.0);
                    peaks[i] = Math.Min(1.0f, Math.Max(0f, scaled * 5.0f));
                }
                else
                {
                    // Linear amplitude scaling
                    peaks[i] = Math.Min(1.0f, Math.Max(0f, maxVal * 50.0f));
                }
            }

            return peaks;
        }
    }
}
