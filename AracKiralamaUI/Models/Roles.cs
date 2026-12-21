namespace AracKiralamaUI.Models
{
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Staff = "Personel";
        public const string Panel = Admin + "," + Staff;
    }
}
