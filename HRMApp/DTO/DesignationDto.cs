namespace HRMApp.DTO
{
    public class CreateDesignationDto
    {
        public string Name { get; set; }
        public int DepartmentId { get; set; }
    }

    public class DesignationResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public bool IsActive { get; set; }
    }
}
