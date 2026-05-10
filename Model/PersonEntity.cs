using GamanetHomework.Common;

namespace GamanetHomework.Model
{
    public class PersonEntity : PropertyChangedBase
    {
        private string _name = string.Empty;
        private string _country = string.Empty;
        private string _address = string.Empty;
        private string _postalZip = string.Empty;
        private string _email = string.Empty;
        private string _phone = string.Empty;

        public string Name
        {
            get => _name;
            set { if (_name.Equals(value) == false) { _name = value; OnPropertyChanged(); } }
        }
        public string Country
        {
            get => _country;
            set { if (_country.Equals(value) == false) { _country = value; OnPropertyChanged(); } }
        }
        public string Address
        {
            get => _address;
            set { if (_address.Equals(value) == false) { _address = value; OnPropertyChanged(); } }
        }
        public string PostalZip
        {
            get => _postalZip;
            set { if (_postalZip.Equals(value) == false) { _postalZip = value; OnPropertyChanged(); } }
        }
        public string Email
        {
            get => _email;
            set { if (_email.Equals(value) == false) { _email = value; OnPropertyChanged(); } }
        }
        public string Phone
        {
            get => _phone;
            set { if (_phone.Equals(value) == false) { _phone = value; OnPropertyChanged(); } }
        }
    }
}