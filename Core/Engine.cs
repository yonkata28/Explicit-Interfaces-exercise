using Interfaces;
using Interfaces.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Core
{
    public class Engine
    {
       

        public void Run()
        {
            IPerson person = null;
            IResident resident = null;
            string input;
            while((input = Console.ReadLine()) != "End")
            {
                string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToArray();
                string name = parts[0];
                string country = parts[1];
                int age = int.Parse(parts[2]);
                Citizen citizen = new Citizen(name, country, age);
                person = citizen;
                resident = citizen;
                Console.WriteLine(person.GetName());
                Console.WriteLine(resident.GetName());

            }

            
           
        }
    }
    
  
}

