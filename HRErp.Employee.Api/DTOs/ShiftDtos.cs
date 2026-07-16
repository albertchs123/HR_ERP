namespace HRErp.Employee.Api.DTOs
{
    public record ShiftDto(int Id, string Name, TimeSpan StartTime, TimeSpan EndTime);
    public record CreateShiftDto(string Name, TimeSpan StartTime, TimeSpan EndTime);
    public record UpdateShiftDto(string Name, TimeSpan StartTime, TimeSpan EndTime);
}
