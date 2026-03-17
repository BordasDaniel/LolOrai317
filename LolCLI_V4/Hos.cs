using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LolCLI_V4
{
    public class Hos
    {
        public string Name { get; private set; }
        public string Title { get; private set; }
        public string Category { get; private set; }
        public string Tag { get; private set; }
        public double HP { get; private set; }
        public double AttackDamage { get; private set; }
        public double AttackDamagePerLevel { get; private set; }

        public Hos(string sor)
        {
            var culture = new System.Globalization.CultureInfo("hu-HU");
            string[] parts = sor.Split(';');
            Name = parts[0];
            Title = parts[1];
            Category = parts[2];
            Tag = parts[3];
            HP = Convert.ToDouble(parts[4], culture);
            AttackDamage = Convert.ToDouble(parts[5], culture);
            AttackDamagePerLevel = Convert.ToDouble(parts[6], culture);
        }

        public double ADLevel(int hosSzint)
        {
            return AttackDamage + AttackDamagePerLevel * (hosSzint - 1);
        }

    }

    
}
