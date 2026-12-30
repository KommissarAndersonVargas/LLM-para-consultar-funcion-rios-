using EmployessToolCalling.Model;
using EmployessToolCalling.Model.Enuns;
using Microsoft.SemanticKernel;
using System.ComponentModel;

namespace EmployessToolCalling.BLL
{
    public class EmployeeBLL
    {
        List<Employee> Employees = new List<Employee>
        {
            new Employee(1,"Larry Newmann", Field.Bussines, 4500), 
            new Employee(2, "Jhon Doe", Field.Manegement, 10000),
            new Employee(3, "Peter Koligov", Field.IT, 6000),
            new Employee(4, "Peter Barker", Field.IT, 5500),
            new Employee(5, "Jhon Beard", Field.Operation, 3400),
            new Employee(6, "Raskolnikov Petrovich", Field.Sales, 5000),
            new Employee(7, "Ruslan Fick", Field.Sales, 5000),
            new Employee(8, "Anatoly Jackson", Field.Sales, 9000),
        };

        [KernelFunction]
        [Description("Retorna a lisat de nomes dos funcionários")]
        public IEnumerable<string> ListEmployes()
        {
            return Employees.Select(e=> e.Name);
        }

        [KernelFunction]
        [Description("Retorna o funcionário com o maior salário, com setor e valor")]
        public string BigestSlary()
        {
            var biggestSalary = Employees.MaxBy(x => x.Salary);
            var biggestSalaryFormated =
                $"O maior salario pertence a {biggestSalary.Name} do setor {biggestSalary.Field}:" 
               + $" {biggestSalary.Salary:C}";

            return biggestSalaryFormated;
        }

        [KernelFunction]
        [Description("Busca funcionários por nome ou parte do nome. Retorna id, setor e salário")]
        public string FindByName([Description("Nome do funcionário a ser encontrado")] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "Informe um nome valido";

            var emploName = Employees.FirstOrDefault(e => e.Name.Contains(name, StringComparison.OrdinalIgnoreCase));

            if (emploName is null)
                return "Usuário nao encontrado";

            var emploNameFormated = $"O funcionário {emploName.Name} tem id: {emploName.Id} e é do setor {emploName.Field}";

            return emploNameFormated;
        }

        [KernelFunction]
        [Description("Encontra um funcionário por ID")]
        public string FindById([Description("Id do funcionário a ser encontrado")]  int emploId)
        {
            var employeeId =  Employees.FirstOrDefault(e => e.Id == emploId);

            if (employeeId is null)
                return "Usuário nao encontrado";

            var employeeIdFormated = $"O funcionário {employeeId.Name} tem id: {employeeId.Id} e é do setor {employeeId.Field}";

            return employeeIdFormated;
        }

        [KernelFunction]
        [Description("Retorna a média slarial da empresa")]
        public string AvarageSalary()
        {
            var avarage = Employees.Average(e => e.Salary);

            var avarageFormated = $"A média salarial é de {avarage} dolares";

            return avarageFormated;
        }

        [KernelFunction]
        [Description("Demite um funcionário. Requer o id; use FindById antes")]
        public string FireById([Description("Nome do funcionário a ser encontrado e desligado da empresa")] int id)
        {
            var employee = Employees.FirstOrDefault(e => e.Id == id);

            if (employee is null)
                return "Usuário nao encontrado";

            Employees.Remove(employee);

            var firedFormated = $"O funcionário {employee.Name} ex Id: {employee.Id} foi desligado";

            return firedFormated;
        }

        [KernelFunction]
        [Description("Contrata um novo funcionário")]
        public string Contratar([Description("Nome do funcionário a ser contratado")] string name,
            [Description("salário do funcionário a ser contratado")] double salary,
            [Description("Área que o novo funcionário vai trabalhar")] Field field)
        {
            if (string.IsNullOrWhiteSpace(name) || salary <= 0)
                return "Nome ou salário inválido";

            var newEmpl = new Employee
            {
                Id = Employees.Count == 0 ? 1 : Employees.Max(f => f.Id) + 2,
                Name = name,
                Salary = salary,
                Field = field
            };

            Employees.Add(newEmpl);

            return $"{newEmpl.Name} contratado com id {newEmpl.Id}";
        }

    }
}
