namespace RahilCore.Application.Common.Constants
{
    public static class InspectionStatus
    {
        public const long PENDING = 7;
        public const long AWAITING_PHOTO = 100;
        public const long SUBMITED = 8;
        public const long UNDER_SCORING = 9;
        public const long AWAITING_APPROVAL = 10;
        public const long REVISION_REQUIRED = 11;
        public const long APPROVED = 93;

        public static readonly long[] AllowedSubmitScoring =
        [
            UNDER_SCORING,
            REVISION_REQUIRED
        ];

        public static readonly long[] AllowedStartScoring =
        [
            SUBMITED,
            REVISION_REQUIRED
        ];
    }
}
