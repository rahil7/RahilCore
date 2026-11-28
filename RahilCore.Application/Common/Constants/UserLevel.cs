namespace RahilCore.Application.Common.Constants
{
    public static class UserLevel
    {
        public const long SA = 48;
        public const long SALES = 49;
        public const long INSPECTOR = 50;
        public const long CLAIM = 51;
        public const long ADMIN_WARRANTY = 52;
        public const long LEADER_SALES = 53;
        public const long LEADER_INSPECTOR = 54;
        public const long LEADER_CLAIM = 55;
    }

    public static class UserLevelCode
    {
        public const string SA = "SA";
        public const string SALES = "SALES";
        public const string INSPECTOR = "INSPECTOR";
        public const string CLAIM = "CLAIM";
        public const string ADMIN_WARRANTY = "ADMIN_WARRANTY";
        public const string LEADER_SALES = "LEADER_SALES";
        public const string LEADER_INSPECTOR = "LEADER_INSPECTOR";
        public const string LEADER_CLAIM = "LEADER_CLAIM";

        public static readonly string[] ALLOWED_MOBILE =
        [
            INSPECTOR,
            LEADER_INSPECTOR
        ];
    }
}
