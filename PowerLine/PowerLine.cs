using System.ComponentModel;
using System.Text;


namespace Model
{
    public partial class PowerLine : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

            // Проверяем сечение только при изменении параметров, связанных с сечением
            if (propertyName == nameof(Current) ||
                propertyName == nameof(CabelCore) ||
                propertyName == nameof(Pha) ||
                propertyName == nameof(LayEnv))
            {
                CheckAndUpdateSection();
            }
        }
    }
}