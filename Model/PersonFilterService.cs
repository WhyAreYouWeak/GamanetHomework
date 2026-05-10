using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamanetHomework.Model
{
    internal class PersonFilterService
    {
        private readonly _AppContext _appContext;

        public PersonFilterService(_AppContext context)
        {
            _appContext = context;
        }

        public List<PersonEntity> GetFilteredAndSorted(List<string> selectedCountries, string sortBy)
{
            var query = _appContext.PersonRepo.Persons.AsEnumerable();

            if (selectedCountries.Count > 0)
                query = query.Where(p => selectedCountries
                            .Contains(p.Country, StringComparer.OrdinalIgnoreCase));

            query = sortBy switch
            {
                "Name" => query.OrderBy(p => p.Name),
                "Country" => query.OrderBy(p => p.Country),
                _ => query
            };

            return query.ToList();
        }

        public List<string> GetAvailableCountries()
        {
            return _appContext.PersonRepo.Persons
                .Select(p => p.Country)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
        }
    }
}
