namespace SecurityMasterclass.EntityLayer.Concrete
{
    public class SecuritySetting
    {
        public int SecuritySettingId { get; set; }


        // =====================================================
        // PASSWORD POLICY
        // =====================================================

        public int MinimumPasswordLength { get; set; } = 8;

        public bool RequireUppercase { get; set; } = true;

        public bool RequireLowercase { get; set; } = true;

        public bool RequireDigit { get; set; } = true;

        public bool RequireSpecialCharacter { get; set; } = true;


        // =====================================================
        // ACCOUNT LOCKOUT
        // =====================================================

        public int MaxFailedAccessAttempts { get; set; } = 5;

        public int LockoutMinutes { get; set; } = 15;

        public bool LockoutAllowedForNewUsers { get; set; } = true;


        // =====================================================
        // ACCOUNT SECURITY
        // =====================================================

        public bool RequireConfirmedEmail { get; set; } = true;

        public bool RequireUniqueEmail { get; set; } = true;


        // =====================================================
        // SESSION SECURITY
        // =====================================================

        public int SecurityStampValidationMinutes { get; set; } = 1;


        // =====================================================
        // SYSTEM
        // =====================================================

        public DateTime UpdatedDate { get; set; } = DateTime.Now;
    }
}