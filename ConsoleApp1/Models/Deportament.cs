class Deportament
{
	public int Id { get; set; }
	public string Name { get; set; }

	public List<Employee> employees = new List<Employee>();

	public void AddEmployee(Employee employee)
	{
		foreach(var item in employees)
		employees.Add(item);
	}
	public Employee GetEmployeeById(int id)
	{
		for(int i = 0; i < employees.Count; i++)
		{
			if (employees[i].Id == id)
				return employees[i];
		}
		return null;
	}
	public void RemoveEmployee(int id)
	{
		for (int i = 0; i < employees.Count; i++)
		{
			if (employees[i].Id == id)
				employees.Remove(employees[i]);
		}
		
	}
}