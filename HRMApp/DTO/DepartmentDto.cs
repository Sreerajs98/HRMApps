namespace HRMApp.DTO
{
    public class CreateDepartmentDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class DepartmentResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}
