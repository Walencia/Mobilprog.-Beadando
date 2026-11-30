
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.Maui.Devices.Sensors;
using u1vva2.Models;

namespace u1vva2.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

        private string latitude = "Nincs adat";
        public string Latitude
        {
            get => latitude;
            set
            {
                latitude = value;
                OnPropertyChanged();
            }
        }

        private string longitude = "Nincs adat";
        public string Longitude
        {
            get => longitude;
            set
            {
                longitude = value;
                OnPropertyChanged();
            }
        }

        private string locationStatus = "⚪ Állapot: Várakozás";
        public string LocationStatus
        {
            get => locationStatus;
            set
            {
                locationStatus = value;
                OnPropertyChanged();
            }
        }

        private MotionData currentMotionData = new MotionData();
        public MotionData CurrentMotionData
        {
            get => currentMotionData;
            set
            {
                currentMotionData = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(XValue));
                OnPropertyChanged(nameof(YValue));
                OnPropertyChanged(nameof(ZValue));
                OnPropertyChanged(nameof(Acceleration));
            }
        }

        public string XValue => $"{CurrentMotionData.X:F2} g";
        public string YValue => $"{CurrentMotionData.Y:F2} g";
        public string ZValue => $"{CurrentMotionData.Z:F2} g";

        public string Acceleration =>
            $"Gyorsulás nagysága: {CurrentMotionData.Magnitude:F2} g";

        private string motionState = "Nincs adat";
        public string MotionState
        {
            get => motionState;
            set
            {
                motionState = value;
                OnPropertyChanged();
            }
        }

        private string direction = "Irány: --°";
        public string Direction
        {
            get => direction;
            set
            {
                direction = value;
                OnPropertyChanged();
            }
        }

        private string cardinalDirection = "Égtáj: --";
        public string CardinalDirection
        {
            get => cardinalDirection;
            set
            {
                cardinalDirection = value;
                OnPropertyChanged();
            }
        }

        private double compassRotation;
        public double CompassRotation
        {
            get => compassRotation;
            set
            {
                compassRotation = value;
                OnPropertyChanged();
            }
        }

        public async Task GetLocationAsync()
        {
            try
            {
                var request = new GeolocationRequest(
                    GeolocationAccuracy.Medium);

                var location =
                    await Geolocation.Default.GetLocationAsync(request);

                if (location != null)
                {
                    Latitude = location.Latitude.ToString("F4");
                    Longitude = location.Longitude.ToString("F4");

                    LocationStatus = "🟢 Állapot: Helymeghatározás sikeres";
                }
                else
                {
                    Latitude = "Nem elérhető";
                    Longitude = "Nem elérhető";
                    LocationStatus = "🔴 Állapot: Nem sikerült a helymeghatározás";
                }
            }
            catch (Exception)
            {
                Latitude = "Hiba";
                Longitude = "Hiba";
                LocationStatus = "🔴 Állapot: Hiba történt";
            }
        }

        public void StartAccelerometer()
        {
            if (Accelerometer.Default.IsSupported &&
                !Accelerometer.Default.IsMonitoring)
            {
                Accelerometer.Default.ReadingChanged +=
                    OnAccelerometerReadingChanged;

                Accelerometer.Default.Start(SensorSpeed.UI);
            }
        }

        public void StopAccelerometer()
        {
            if (Accelerometer.Default.IsMonitoring)
            {
                Accelerometer.Default.ReadingChanged -=
                    OnAccelerometerReadingChanged;

                Accelerometer.Default.Stop();
            }
        }

        private void OnAccelerometerReadingChanged(
            object? sender,
            AccelerometerChangedEventArgs e)
        {
            var reading = e.Reading;

            double magnitude = Math.Sqrt(
                reading.Acceleration.X * reading.Acceleration.X +
                reading.Acceleration.Y * reading.Acceleration.Y +
                reading.Acceleration.Z * reading.Acceleration.Z);

            MainThread.BeginInvokeOnMainThread(() =>
            {
                CurrentMotionData = new MotionData
                {
                    X = reading.Acceleration.X,
                    Y = reading.Acceleration.Y,
                    Z = reading.Acceleration.Z,
                    Magnitude = magnitude
                };

                MotionState = Math.Abs(magnitude - 1.0) < 0.1
                    ? "Nyugalomban"
                    : "Mozgásban";
            });
        }

        public void StartCompass()
        {
            if (Compass.Default.IsSupported &&
                !Compass.Default.IsMonitoring)
            {
                Compass.Default.ReadingChanged +=
                    OnCompassReadingChanged;

                Compass.Default.Start(SensorSpeed.UI);
            }
        }

        public void StopCompass()
        {
            if (Compass.Default.IsMonitoring)
            {
                Compass.Default.ReadingChanged -=
                    OnCompassReadingChanged;

                Compass.Default.Stop();
            }
        }

        private void OnCompassReadingChanged(
            object? sender,
            CompassChangedEventArgs e)
        {
            double heading = Math.Round(
                e.Reading.HeadingMagneticNorth);

            MainThread.BeginInvokeOnMainThread(() =>
            {
                Direction = $"Irány: {heading:F0}°";
                CardinalDirection =
                    $"Égtáj: {GetCardinalDirection(heading)}";

                CompassRotation = -heading;
            });
        }

        private string GetCardinalDirection(double heading)
        {
            if (heading >= 337.5 || heading < 22.5)
                return "Észak";

            else if (heading < 67.5)
                return "Északkelet";

            else if (heading < 112.5)
                return "Kelet";

            else if (heading < 157.5)
                return "Délkelet";

            else if (heading < 202.5)
                return "Dél";

            else if (heading < 247.5)
                return "Délnyugat";

            else if (heading < 292.5)
                return "Nyugat";

            else
                return "Északnyugat";
        }
    }
}
