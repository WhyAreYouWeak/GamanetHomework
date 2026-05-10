using System.Collections.ObjectModel;
using GamanetHomework.Common;
using GamanetHomework.Model;

namespace GamanetHomework.UI.Windows
{
    internal class MainWindowViewModel : PropertyChangedBase
    {
        private readonly _AppContext _appContext;
        private string _selectedSort = string.Empty;
        private string _countryFilterHeader = "All Countries";

        public ObservableCollection<PersonEntity> DisplayedPersons { get; }
            = new ObservableCollection<PersonEntity>();

        public ObservableCollection<CountryFilterItem> CountryFilters { get; }
            = new ObservableCollection<CountryFilterItem>();

        public string CountryFilterHeader
        {
            get => _countryFilterHeader;
            private set
            {
                if (_countryFilterHeader.Equals(value) == false)
                {
                    _countryFilterHeader = value;
                    OnPropertyChanged();
                }
            }
        }

        public MainWindowViewModel(_AppContext context)
        {
            _appContext = context;
        }

        public async Task LoadPersons()
        {
            await _appContext.PersonRepo.LoadDataAsync();
            RefreshCountryFilters();
            RefreshDisplayedPersons();
        }

        public void OnCountryFilterChanged()
        {
            RefreshCountryFilterHeader();
            RefreshDisplayedPersons();
        }

        public void ApplySort(string sortBy)
        {
            _selectedSort = sortBy;
            RefreshDisplayedPersons();
        }

        private void RefreshCountryFilters()
        {
            var service = new PersonFilterService(_appContext);
            var countries = service.GetAvailableCountries();

            CountryFilters.Clear();
            foreach (var country in countries)
                CountryFilters.Add(new CountryFilterItem { Name = country });
        }

        private void RefreshCountryFilterHeader()
        {
            var selected = CountryFilters.Where(c => c.IsSelected).ToList();

            CountryFilterHeader = selected.Count switch
            {
                0 => "All Countries",
                1 => selected[0].Name,
                _ => $"{selected[0].Name} (+{selected.Count - 1})"
            };
        }

        private void RefreshDisplayedPersons()
        {
            var selectedCountries = CountryFilters
                .Where(c => c.IsSelected)
                .Select(c => c.Name)
                .ToList();

            var service = new PersonFilterService(_appContext);
            var persons = service.GetFilteredAndSorted(selectedCountries, _selectedSort);

            DisplayedPersons.Clear();
            foreach (var person in persons)
                DisplayedPersons.Add(person);
        }
    }
}