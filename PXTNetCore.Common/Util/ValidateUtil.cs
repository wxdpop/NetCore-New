using System.Text.RegularExpressions;

namespace PXTNetCore.Common
{
    public static class ValidateUtil
    {
        /**
         * 正则：手机号（精确）
         * <p>移动：134(0-8)、135、136、137、138、139、147、150、151、152、157、158、159、178、182、183、184、187、188、198</p>
         * <p>联通：130、131、132、145、155、156、175、176、185、186、166</p>
         * <p>电信：133、153、173、177、180、181、189、199</p>
         * <p>全球星：1349</p>
         * <p>虚拟运营商：170</p>
         */
        private const string REGEX_MOBILE_EXACT = @"^((13[0-9])|(14[5,7])|(15[0-3,5-9])|(17[0,3,5-8])|(18[0-9])|166|198|199|(147))\d{8}$";
        private const string REGEX_EMAIL = @"^(\w+)(\.\w+)*@(\w+)(\.\w+)*.(\w+)$";

        /// <summary>
        /// 判断是不是合法的手机号码
        /// </summary>
        /// <param name="phone"></param>
        /// <returns></returns>
        public static bool IsPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;

            return new Regex(REGEX_MOBILE_EXACT).IsMatch(phone);
        }

        /// <summary>
        /// 判断是不是合法的邮箱
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public static bool IsEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;

            return new Regex(REGEX_EMAIL).IsMatch(email);
        }
    }
}
