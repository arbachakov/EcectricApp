using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    internal class Transformer
    {

        public event PropertyChangedEventHandler? PropertyChanged;

        private double _power;
        private double _resistance;

        public double Power
        {
            get => _power;
            set
            {
                _power = value;
                OnPropertyChanged(nameof(Power));
                UpdateResistanceFromData();
            }
        }

        public double Resistance
        {
            get => _resistance;
            set
            {
                _resistance = value;
                OnPropertyChanged(nameof(Resistance));
            }
        }

        private void UpdateResistanceFromData()
        {
            if (Excell.TransformerData.TryGetValue(Power, out double resistance))
            {
                Resistance = resistance;
            }
            else
            {
                Resistance = 0;
            }
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
