using GamanetHomework.DataSource;
using System.IO;

namespace GamanetHomework.Model
{
    internal static class PersonEntityExt
    {
        public static bool CopyFrom(this PersonEntity to, PersonEntity from)
        {
            to.Name = from.Name;
            to.Country = from.Country;
            to.Address = from.Address;
            to.PostalZip = from.PostalZip;
            to.Email = from.Email;
            to.Phone = from.Phone;
            return true;
        }

        public static bool CopyFrom(this PersonEntity to, CsvPersonRecord from)
        {
            if (string.IsNullOrWhiteSpace(from.Name))
                throw new InvalidDataException("PersonEntity: Name is missing in CSV");
            if (string.IsNullOrWhiteSpace(from.Country))
                throw new InvalidDataException("PersonEntity: Country is missing in CSV");
            if (string.IsNullOrWhiteSpace(from.Phone))
                throw new InvalidDataException("PersonEntity: Phone is missing in CSV");

            to.Name = from.Name;
            to.Country = from.Country;
            to.Address = from.Address;
            to.PostalZip = from.PostalZip;
            to.Email = from.Email;
            to.Phone = from.Phone;
            return true;
        }
    }
}