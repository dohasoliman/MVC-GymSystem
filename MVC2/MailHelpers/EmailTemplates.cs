using System.Net;

namespace MVC2.MailHelpers
{
    public static class EmailTemplates
    {
        public static string ResetPassword(string userName, string resetLink)
        {
            var name = WebUtility.HtmlEncode(userName);
            return "";
        }
    }
}
