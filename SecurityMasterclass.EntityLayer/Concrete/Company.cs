namespace SecurityMasterclass.EntityLayer.Concrete
{
    public class Company
    {
        public string CompanyId { get; set; } = Guid.NewGuid().ToString();

        public string Name { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public ICollection<AppUser> Users { get; set; } = new List<AppUser>();


        public ICollection<CompanyRole> CompanyRoles { get; set; } = new List<CompanyRole>();
    }
}