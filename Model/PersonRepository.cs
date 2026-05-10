using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.ObjectModel;
using GamanetHomework.DataSource;

namespace GamanetHomework.Model
{
    public class PersonRepository
    {
        private readonly _AppContext _appContext;

        /// <summary>
        /// Bindable collection – NEVER deleted, always cleared and repopulated.
        /// </summary>
        public ObservableCollection<PersonEntity> Persons { get; }
            = new ObservableCollection<PersonEntity>();

        public PersonRepository(_AppContext context)
        {
            _appContext = context;
        }

        /// <summary>Called from ViewModel, NOT from constructor.</summary>
        public async Task<bool> LoadDataAsync()
        {
            var persons = await new CsvPersonDataSource(_appContext).LoadPersonsAsync();

            Persons.Clear();
            foreach (var item in persons)
                Persons.Add(item);

            return true;
        }
    }
}
