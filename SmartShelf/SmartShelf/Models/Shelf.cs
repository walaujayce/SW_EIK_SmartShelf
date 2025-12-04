using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Animation;
using static SmartShelf.Utils.Enums;

namespace SmartShelf.Models
{
    public class Shelf : INotifyPropertyChanged
    {
        private ESize _size;
        public ESize Size
        {
            get => _size;
            set
            {
                _size = value;
                OnPropertyChanged(nameof(Size));
            }
        }
        private string _name = "";
        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }
        private int _ratio;
        public int Ratio
        {
            get => _ratio;
            set
            {
                _ratio = value;
                OnPropertyChanged(nameof(Ratio));
            }
        }
        private EStatus _status;
        public EStatus Status
        {
            get => _status;
            set
            {
                _status = value;
                OnPropertyChanged(nameof(Status));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
