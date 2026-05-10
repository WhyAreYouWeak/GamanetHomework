using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using GamanetHomework.Common;

namespace GamanetHomework.Model
{
    internal class CountryFilterItem : PropertyChangedBase
    {
        private string _name = string.Empty;
        private bool _isSelected;

        public string Name
        {
            get => _name;
            set { if (_name.Equals(value) == false) { _name = value; OnPropertyChanged(); } }
        }

        public bool IsSelected
        {
            get => _isSelected;
            set { if (_isSelected.Equals(value) == false) { _isSelected = value; OnPropertyChanged(); } }
        }
    }
}
