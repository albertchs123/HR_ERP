namespace HRErp.Employee.Api.DTOs
{
    public record DepartmentDto(int Id, string Code, string Name, int TotalEmployees);
    public record CreateDepartmentDto(string Code, string Name);
    public record UpdateDepartmentDto(string Code, string Name);
}
