using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Threading.Tasks;
using static Model.PowerLine;
using System.Windows.Forms;

namespace Model
{
    public partial class PowerLine
    {

        private static readonly List<double> _validVoltages = new() { 0.220, 0.380 };
        private static readonly List<double> _nominalCurrents = new() { 6, 8, 10, 13, 16, 20, 25, 32, 40, 50, 63, 80, 100, 125 };

        private string _mark;
        private double _power;
        private double _cos = 0.95;
        private double _current;
        private string _rec = "";
        private double _nominalCurrentBreaker;
        private double _uncouplingCurrentBreaker;
        private string _currentRecBreaker = "";
        private double _section;
        private double _voltageDrop;
        private double _resultVoltageDrop;
        private double _length;
        private double _voltageFromSystem;

        public double VoltageFromSystem
        {
            get => _voltageFromSystem;
            set
            {
                _voltageFromSystem = value;
                OnPropertyChanged(nameof(VoltageFromSystem));
                UpdateCurrent();
                UpdateVoltageDrop(Pha, CabelCore);
            }
        }

        private CabelCoreMat _CabelCoreMat;
        private Phase _pha;
        private LayingEnvironment _layingEnvironment;


        public PowerLine Parent { get; private set; } // Родительская ЛЭП
        public List<PowerLine> Children { get; private set; } = new(); // Дочерние ЛЭП
        public int Level { get; private set; } // Уровень вложенности (0 для корневой ЛЭП)

        public CabelCoreMat CabelCore
        {
            get => _CabelCoreMat;
            set
            {
                _CabelCoreMat = value;
                OnPropertyChanged(nameof(CabelCore));
                UpdateVoltageDrop(Pha, CabelCore);
            }
        }

        public LayingEnvironment LayEnv
        {
            get => _layingEnvironment;
            set
            {
                if (_layingEnvironment != value)
                {
                    _layingEnvironment = value;
                    OnPropertyChanged(nameof(LayEnv));
                }
            }
        }

        public Phase Pha
        {
            get => _pha;
            set
            {
                if (_pha != value)
                {
                    _pha = value;
                    OnPropertyChanged(nameof(Pha));
                    UpdateVoltageDrop(_pha, _CabelCoreMat);
                }
            }
        }

        public string Mark
        {
            get => _mark;
            set
            {
                _mark = value;
                OnPropertyChanged(nameof(Mark));
            }
        }

        public double Length
        {
            get => _length;
            set
            {
                _length = value;
                OnPropertyChanged(nameof(Length));
                UpdateVoltageDrop(Pha, CabelCore);
            }
        }

        public double Power
        {
            get => _power;
            set
            {
                _power = value;
                OnPropertyChanged(nameof(Power));
                UpdateCurrent(); // Автоматический пересчет
                UpdateVoltageDrop(_pha, _CabelCoreMat);
            }
        }

        public double Cos
        {
            get => _cos;
            set
            {
                _cos = value;
                OnPropertyChanged(nameof(Cos));
                UpdateCurrent(); // Автоматический пересчет
            }
        }

        public double Current
        {
            get => _current;
            private set
            {
                _current = value;
                OnPropertyChanged(nameof(Current));
                GetCurrentRec(value); // Рекомендации по току
            }
        }

        public double VoltageDrop
        {
            get => _voltageDrop;
            private set
            {
                _voltageDrop = value;
                OnPropertyChanged(nameof(VoltageDrop));
                UpdateResultVoltageDrop();
            }
        }

        public double ResultVoltageDrop
        {
            get => _resultVoltageDrop;
            set
            {
                _resultVoltageDrop = value;
                OnPropertyChanged(nameof(ResultVoltageDrop));
            }
        }


        public string Rec
        {
            get => _rec;
            set
            {
                _rec = value;
                OnPropertyChanged(nameof(Rec));
            }
        }

        public double NominalCurrentBreaker
        {
            get => _nominalCurrentBreaker;
            set
            {
                _nominalCurrentBreaker = value;
                OnPropertyChanged(nameof(NominalCurrentBreaker));
                CalculateUncouplingCurrentBreaker(); // Автоматический пересчет

            }
        }

        public double UncouplingCurrentBreaker
        {
            get => _uncouplingCurrentBreaker;
            set
            {
                _uncouplingCurrentBreaker = value;
                OnPropertyChanged(nameof(UncouplingCurrentBreaker));
            }
        }

        public string CurrentRecBreaker
        {
            get => _currentRecBreaker;
            set
            {
                _currentRecBreaker = value;
                OnPropertyChanged(nameof(CurrentRecBreaker));
            }
        }


        public double Section
        {
            get => _section;
            set
            {
                _section = value;
                OnPropertyChanged(nameof(Section));
                UpdateVoltageDrop(Pha, CabelCore);
            }
        }


        private string _hintMessage = "";
        private System.Drawing.Color _hintColor = System.Drawing.Color.Black;

        public string HintMessage
        {
            get => _hintMessage;
            set
            {
                _hintMessage = value;
                OnPropertyChanged(nameof(HintMessage));
            }
        }

        public System.Drawing.Color HintColor
        {
            get => _hintColor;
            set
            {
                _hintColor = value;
                OnPropertyChanged(nameof(HintColor));
            }
        }
    }
}
