namespace HRErp.Employee.Api.DTOs
{
    public record PositionDto(int Id, string Name, int Level);
    public record CreatePositionDto(string Name, int Level);
    public record UpdatePositionDto(string Name, int Level);
}
