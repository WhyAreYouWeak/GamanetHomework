using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamanetHomework.Model
{
    /// <summary>
    /// Application Context – one instance for the entire app lifetime.
    /// All repositories are registered and distributed from here.
    /// </summary>
    public class _AppContext
    {
        public PersonRepository PersonRepo { get; }

        public _AppContext()
        {
            PersonRepo = new PersonRepository(this);
        }
    }
}
