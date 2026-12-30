using EmployessToolCalling.Model.Enuns;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployessToolCalling.Model
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Field Field { get; set; }
        public double Salary { get; set; }

        public Employee(int id, string name, Field field, double salary)
        {
            Id = id;
            Name = name;
            Field = field;
            Salary = salary;
        }
        public Employee() { }
    }
}
