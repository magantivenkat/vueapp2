using GoRegister.ApplicationCore.Data.Models;
using Org.BouncyCastle.Asn1.Ocsp;

namespace GoRegister.ApplicationCore.Helpers
{
    public static class Constants
    {
        public const string DefaultEmailTemplateProjectName = "default mrf template";
        public const string BaseMRFEmail = "Base MRF Email";
        public const string MRFApproverReviewEmail = "MRF Approver Review Email";
        public const string MRFApproverReminderEmail = "MRF Approver Reminder Email";
        public const string MRFRequestorSubmittingEmailWithApprovalFlow = "MRF Requestor Submitting Email With Approval Flow";
        public const string MRFRequestorApprovedEmail = "MRF Requestor Approved Email";
        public const string MRFRequestorDeclinedEmail = "MRF Requestor Declined Email";
    }
}
