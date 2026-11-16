using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baza_uchet
{
    internal static class DbConfig
    {
        public const string ConnectionString =
            "Server=localhost;Database=BazaUchetDev;" +
            "Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";
    }
}