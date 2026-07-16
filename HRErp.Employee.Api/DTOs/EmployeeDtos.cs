namespace HRErp.Employee.Api.DTOs
{
    public record EmployeeDto(
    int Id, string EmployeeCode, string FullName, string Gender, DateTime BirthDate,
    string Address, string Phone, int DepartmentId, string DepartmentName,
    int PositionId, string PositionName, int ShiftId, string ShiftName,
    TimeSpan ShiftStartTime, TimeSpan ShiftEndTime,
    DateTime JoinDate, string Status, int? UserId);

    public record CreateEmployeeDto(
    string EmployeeCode, string FullName, string Gender, DateTime BirthDate,
    string Address, string Phone, int DepartmentId, int PositionId, int ShiftId, DateTime JoinDate);

    public record UpdateEmployeeDto(
    string FullName, string Gender, DateTime BirthDate, string Address, string Phone,
    int DepartmentId, int PositionId, int ShiftId, string Status);

    public record LinkUserDto(int UserId);
}
