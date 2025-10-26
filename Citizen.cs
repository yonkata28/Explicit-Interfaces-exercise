using Interfaces.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public class Citizen : IPerson, IResident
    {
        public Citizen(string name,string country,int age)
        {
            Name = name;
            Age = age;
            Country = country;
        }

        public string Name { get;protected set; }

        public int Age { get;protected set; }

        public string Country { get;protected set; }

         string IPerson.GetName()
        {
            return this.Name;
        }
        string IResident.GetName()
        {
            return $"Mr/Ms/Mrs {this.Name}";
        }
    }
}
