using System.Runtime.InteropServices.Marshalling;

class Employee
{
	public int Id { get; set; }
	public string Name { get; set; }
	public int Salary { get; set; }

	public string ShowInfo()
	{
		return $"Id: {Id} Name: {Name} Salary: {Salary}";
	}

	public Employee(int id, string name, int salary)
	{
		Id = id;
		Name = name;
		Salary = salary;
	}
		

}
