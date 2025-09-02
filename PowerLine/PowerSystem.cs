using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Model.PowerLine;

namespace Model
{
    internal class PowerSystem
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public enum VoltageStandard
        {
            [Description("230/400 В")]
            Standard230_400,

            [Description("220/380 В")]
            Standard220_380
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private VoltageStandard _currentStandard = VoltageStandard.Standard230_400;

        public double Phase3Voltage
        {
            get
            {
                if (CurrentStandard == VoltageStandard.Standard230_400)
                {
                    return 0.4;
                }
                else if (CurrentStandard == VoltageStandard.Standard220_380)
                {
                    return 0.38;
                }
                else
                {
                    throw new Exception("Не выбран стандарт");
                }

            }
        }

        public double Phase1Voltage
        {
            get
            {
                if (CurrentStandard == VoltageStandard.Standard230_400)
                {
                    return 0.23;
                }
                else if (CurrentStandard == VoltageStandard.Standard220_380)
                {
                    return 0.22;
                }
                else
                {
                    throw new Exception("Не выбран стандарт");
                }

            }
        }

        public double GetVoltageForPhase(Phase phase)
        {
            if(phase == Phase.P3)
            {
                return Phase3Voltage;
            }
            else if (phase == Phase.P1)
            {
                return Phase1Voltage;
            }
            else
            {
                throw new Exception("Не выбран стандарт");
            }
        }

        public VoltageStandard CurrentStandard
        {
            get => _currentStandard;
            set
            {
                _currentStandard = value;
                OnPropertyChanged(nameof(CurrentStandard));
                OnPropertyChanged(nameof(Phase3Voltage));
                OnPropertyChanged(nameof(Phase1Voltage));
            }
        }
    }
}
