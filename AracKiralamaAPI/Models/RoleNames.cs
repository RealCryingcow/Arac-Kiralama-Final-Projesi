namespace AracKiralamaAPI.Models
{
    public static class RoleNames
    {
        public const string Admin = "Admin";
        public const string Staff = "Personel";
        public const string Member = "Uye";
        public const string Panel = Admin + "," + Staff;

        public static readonly string[] System = { Admin, Staff, Member };
    }
}
