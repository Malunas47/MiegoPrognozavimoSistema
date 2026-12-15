using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MiegoPrognozavimoSistema.Models;
using MiegoPrognozavimoSistema.Repositories;

namespace MiegoPrognozavimoSistema.Services
{
    public class PrisijungimoService
    {
        private readonly NaudotojasRepository naudotojasRepository;

        public PrisijungimoService()
        {
            naudotojasRepository = new NaudotojasRepository();
        }

        public Naudotojas? Prisijungti(string vardas, string pavarde)
        {
            if (string.IsNullOrWhiteSpace(vardas) || string.IsNullOrWhiteSpace(pavarde))
            {
                return null;
            }

            return naudotojasRepository.RastiPagalVardaPavarde(vardas.Trim(), pavarde.Trim());
        }
    }
}
