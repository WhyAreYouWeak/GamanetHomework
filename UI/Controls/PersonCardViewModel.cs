using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using GamanetHomework.Model;

namespace GamanetHomework.UI.Controls
{
    internal class PersonCardViewModel
    {
        public PersonEntity Person { get; }

        public PersonCardViewModel(PersonEntity person)
        {
            Person = person;
        }
    }
}
