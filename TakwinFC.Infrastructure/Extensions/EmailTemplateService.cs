using System.Text;

namespace TakwinFC.Infrastructure.Services
{
    public interface IEmailTemplateService
    {
        string GetEmailVerificationTemplate(string userName, string verificationLink, string language);
        string GetPasswordResetTemplate(string userName, string resetLink, string language);
        string GetWelcomeTemplate(string userName, string language);
        string GetPlayerRegistrationTemplate(string parentName, string playerName, string academyName, string language);
    }

    public class EmailTemplateService : IEmailTemplateService
    {
        public string GetEmailVerificationTemplate(string userName, string verificationLink, string language)
        {
            var isArabic = language?.ToLower() == "ar";
            var direction = isArabic ? "rtl" : "ltr";
            var align = isArabic ? "right" : "left";

            var translations = isArabic ? new
            {
                Title = "تأكيد البريد الإلكتروني",
                Greeting = $"مرحباً {userName}،",
                Message = "شكراً لتسجيلك في تكوين! نحن متحمسون لانضمامك إلينا.",
                Instruction = "للبدء، يرجى تأكيد عنوان بريدك الإلكتروني بالنقر على الزر أدناه:",
                ButtonText = "تأكيد البريد الإلكتروني",
                AlternativeText = "إذا لم يعمل الزر، يمكنك نسخ ولصق الرابط التالي في متصفحك:",
                ExpiryNote = "هذا الرابط صالح لمدة 24 ساعة.",
                SecurityNote = "إذا لم تقم بإنشاء حساب، يرجى تجاهل هذا البريد الإلكتروني.",
                Footer = "مع أطيب التحيات،<br>فريق تكوين",
                Copyright = "© 2024 تكوين. جميع الحقوق محفوظة."
            } : new
            {
                Title = "Email Verification",
                Greeting = $"Hello {userName},",
                Message = "Thank you for registering with Takwin! We're excited to have you on board.",
                Instruction = "To get started, please verify your email address by clicking the button below:",
                ButtonText = "Verify Email Address",
                AlternativeText = "If the button doesn't work, you can copy and paste the following link into your browser:",
                ExpiryNote = "This link will expire in 24 hours.",
                SecurityNote = "If you didn't create an account, please ignore this email.",
                Footer = "Best regards,<br>The Takwin Team",
                Copyright = "© 2024 Takwin. All rights reserved."
            };

            return $@"
<!DOCTYPE html>
<html lang=""{(isArabic ? "ar" : "en")}"" dir=""{direction}"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <title>{translations.Title}</title>
    <style>
        body {{
            margin: 0;
            padding: 0;
            font-family: {(isArabic ? "'Segoe UI', 'Cairo', Arial, sans-serif" : "'Segoe UI', Tahoma, Geneva, Verdana, sans-serif")};
            background-color: #f4f7fa;
            direction: {direction};
        }}
        .email-container {{
            max-width: 600px;
            margin: 0 auto;
            background-color: #ffffff;
            border-radius: 8px;
            overflow: hidden;
            box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
        }}
        .header {{
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            padding: 40px 20px;
            text-align: center;
        }}
        .header h1 {{
            color: #ffffff;
            margin: 0;
            font-size: 28px;
            font-weight: 600;
        }}
        .content {{
            padding: 40px 30px;
            text-align: {align};
        }}
        .greeting {{
            font-size: 18px;
            color: #333333;
            margin-bottom: 15px;
            font-weight: 500;
        }}
        .message {{
            font-size: 16px;
            color: #555555;
            line-height: 1.6;
            margin-bottom: 25px;
        }}
        .button-container {{
            text-align: center;
            margin: 35px 0;
        }}
        .verify-button {{
            display: inline-block;
            padding: 14px 40px;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: #ffffff;
            text-decoration: none;
            border-radius: 6px;
            font-size: 16px;
            font-weight: 600;
            transition: transform 0.2s;
        }}
        .verify-button:hover {{
            transform: translateY(-2px);
        }}
        .alternative-link {{
            margin-top: 30px;
            padding: 20px;
            background-color: #f8f9fa;
            border-radius: 6px;
            border-{(isArabic ? "right" : "left")}: 4px solid #667eea;
        }}
        .alternative-link p {{
            font-size: 14px;
            color: #666666;
            margin-bottom: 10px;
        }}
        .link-text {{
            word-break: break-all;
            font-size: 13px;
            color: #667eea;
            text-decoration: none;
        }}
        .info-box {{
            background-color: #fff3cd;
            border-{(isArabic ? "right" : "left")}: 4px solid #ffc107;
            padding: 15px;
            border-radius: 6px;
            margin: 20px 0;
        }}
        .info-box p {{
            margin: 0;
            font-size: 14px;
            color: #856404;
        }}
        .security-note {{
            margin-top: 30px;
            padding: 15px;
            background-color: #e7f3ff;
            border-radius: 6px;
            font-size: 14px;
            color: #004085;
        }}
        .footer {{
            background-color: #f8f9fa;
            padding: 30px;
            text-align: center;
            border-top: 1px solid #e9ecef;
        }}
        .footer p {{
            margin: 5px 0;
            font-size: 14px;
            color: #6c757d;
        }}
        .social-links {{
            margin: 20px 0;
        }}
        .social-links a {{
            display: inline-block;
            margin: 0 10px;
            color: #667eea;
            text-decoration: none;
            font-size: 14px;
        }}
        @media only screen and (max-width: 600px) {{
            .content {{
                padding: 30px 20px;
            }}
            .header h1 {{
                font-size: 24px;
            }}
            .verify-button {{
                padding: 12px 30px;
                font-size: 14px;
            }}
        }}
    </style>
</head>
<body>
    <div style=""padding: 20px;"">
        <div class=""email-container"">
            <div class=""header"">
                <h1>{translations.Title}</h1>
            </div>
            
            <div class=""content"">
                <p class=""greeting"">{translations.Greeting}</p>
                
                <p class=""message"">
                    {translations.Message}
                </p>
                
                <p class=""message"">
                    {translations.Instruction}
                </p>
                
                <div class=""button-container"">
                    <a href=""{verificationLink}"" class=""verify-button"">{translations.ButtonText}</a>
                </div>
                
                <div class=""info-box"">
                    <p><strong>⏱️</strong> {translations.ExpiryNote}</p>
                </div>
                
                <div class=""alternative-link"">
                    <p>{translations.AlternativeText}</p>
                    <a href=""{verificationLink}"" class=""link-text"">{verificationLink}</a>
                </div>
                
                <div class=""security-note"">
                    <p><strong>🔒</strong> {translations.SecurityNote}</p>
                </div>
                
                <p class=""message"" style=""margin-top: 30px;"">
                    {translations.Footer}
                </p>
            </div>
            
            <div class=""footer"">
                <p>{translations.Copyright}</p>
            </div>
        </div>
    </div>
</body>
</html>";
        }

        public string GetPasswordResetTemplate(string userName, string resetLink, string language)
        {
            var isArabic = language?.ToLower() == "ar";
            var direction = isArabic ? "rtl" : "ltr";
            var align = isArabic ? "right" : "left";

            var translations = isArabic ? new
            {
                Title = "إعادة تعيين كلمة المرور",
                Greeting = $"مرحباً {userName}،",
                Message = "تلقينا طلباً لإعادة تعيين كلمة المرور الخاصة بحسابك.",
                Instruction = "إذا قمت بطلب ذلك، انقر على الزر أدناه لإعادة تعيين كلمة المرور:",
                ButtonText = "إعادة تعيين كلمة المرور",
                ExpiryNote = "هذا الرابط صالح لمدة ساعة واحدة فقط.",
                SecurityNote = "إذا لم تطلب إعادة تعيين كلمة المرور، يرجى تجاهل هذا البريد. حسابك آمن.",
                Footer = "مع أطيب التحيات،<br>فريق تكوين"
            } : new
            {
                Title = "Password Reset",
                Greeting = $"Hello {userName},",
                Message = "We received a request to reset the password for your account.",
                Instruction = "If you made this request, click the button below to reset your password:",
                ButtonText = "Reset Password",
                ExpiryNote = "This link will expire in 1 hour.",
                SecurityNote = "If you didn't request a password reset, please ignore this email. Your account is secure.",
                Footer = "Best regards,<br>The Takwin Team"
            };

            return GetGenericTemplate(translations.Title, translations.Greeting, translations.Message,
                translations.Instruction, resetLink, translations.ButtonText, translations.ExpiryNote,
                translations.SecurityNote, translations.Footer, direction, align, isArabic);
        }

        public string GetWelcomeTemplate(string userName, string language)
        {
            var isArabic = language?.ToLower() == "ar";
            var direction = isArabic ? "rtl" : "ltr";
            var align = isArabic ? "right" : "left";

            var translations = isArabic ? new
            {
                Title = "مرحباً بك في تكوين!",
                Greeting = $"مرحباً {userName}،",
                Message = "تم تأكيد بريدك الإلكتروني بنجاح! نحن سعداء بانضمامك إلى مجتمع تكوين.",
                Instruction = "يمكنك الآن البدء في استخدام جميع ميزات المنصة. ابدأ رحلتك معنا!",
                ButtonText = "الذهاب إلى لوحة التحكم",
                Footer = "مع أطيب التحيات،<br>فريق تكوين"
            } : new
            {
                Title = "Welcome to Takwin!",
                Greeting = $"Hello {userName},",
                Message = "Your email has been successfully verified! We're thrilled to have you join the Takwin community.",
                Instruction = "You can now start using all platform features. Begin your journey with us!",
                ButtonText = "Go to Dashboard",
                Footer = "Best regards,<br>The Takwin Team"
            };

            return GetGenericTemplate(translations.Title, translations.Greeting, translations.Message,
                translations.Instruction, "#", translations.ButtonText, "", "",
                translations.Footer, direction, align, isArabic);
        }

        public string GetPlayerRegistrationTemplate(string parentName, string playerName, string academyName, string language)
        {
            var isArabic = language?.ToLower() == "ar";
            var direction = isArabic ? "rtl" : "ltr";
            var align = isArabic ? "right" : "left";

            var translations = isArabic ? new
            {
                Title = "تسجيل لاعب جديد",
                Greeting = $"مرحباً {parentName}،",
                Message = $"نود إعلامك بأنه تم تسجيل اللاعب <strong>{playerName}</strong> بنجاح في أكاديمية {academyName}.",
                Instruction = "نحن متحمسون لاستقبال اللاعب الجديد في عائلة تكوين! سيتم التواصل معكم قريباً بشأن الخطوات التالية وجدول التدريب.",
                ContactTitle = "للاستفسارات:",
                ContactInfo = "إذا كان لديكم أي أسئلة أو استفسارات، لا تترددوا في التواصل معنا.",
                Footer = "مع أطيب التحيات،<br>فريق " + academyName
            } : new
            {
                Title = "New Player Registration",
                Greeting = $"Hello {parentName},",
                Message = $"We are pleased to inform you that <strong>{playerName}</strong> has been successfully registered at {academyName}.",
                Instruction = "We are excited to welcome the new player to the Takwin family! You will be contacted soon regarding the next steps and training schedule.",
                ContactTitle = "For Inquiries:",
                ContactInfo = "If you have any questions or concerns, please don't hesitate to contact us.",
                Footer = "Best regards,<br>" + academyName + " Team"
            };

            return GetGenericTemplate(translations.Title, translations.Greeting, translations.Message,
                translations.Instruction, "#", "", "", translations.ContactInfo,
                translations.Footer, direction, align, isArabic);
        }

        private string GetGenericTemplate(string title, string greeting, string message, string instruction,
            string link, string buttonText, string expiryNote, string securityNote, string footer,
            string direction, string align, bool isArabic)
        {
            var expirySection = !string.IsNullOrEmpty(expiryNote) ? $@"
                <div class=""info-box"">
                    <p><strong>⏱️</strong> {expiryNote}</p>
                </div>" : "";

            var securitySection = !string.IsNullOrEmpty(securityNote) ? $@"
                <div class=""security-note"">
                    <p><strong>🔒</strong> {securityNote}</p>
                </div>" : "";

            var linkSection = link != "#" ? $@"
                <div class=""alternative-link"">
                    <p>{(isArabic ? "أو انسخ الرابط التالي:" : "Or copy this link:")}</p>
                    <a href=""{link}"" class=""link-text"">{link}</a>
                </div>" : "";

            return $@"
<!DOCTYPE html>
<html lang=""{(isArabic ? "ar" : "en")}"" dir=""{direction}"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <title>{title}</title>
    <style>
        body {{
            margin: 0;
            padding: 0;
            font-family: {(isArabic ? "'Segoe UI', 'Cairo', Arial, sans-serif" : "'Segoe UI', Tahoma, Geneva, Verdana, sans-serif")};
            background-color: #f4f7fa;
            direction: {direction};
        }}
        .email-container {{
            max-width: 600px;
            margin: 0 auto;
            background-color: #ffffff;
            border-radius: 8px;
            overflow: hidden;
            box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
        }}
        .header {{
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            padding: 40px 20px;
            text-align: center;
        }}
        .header h1 {{
            color: #ffffff;
            margin: 0;
            font-size: 28px;
            font-weight: 600;
        }}
        .content {{
            padding: 40px 30px;
            text-align: {align};
        }}
        .greeting {{
            font-size: 18px;
            color: #333333;
            margin-bottom: 15px;
            font-weight: 500;
        }}
        .message {{
            font-size: 16px;
            color: #555555;
            line-height: 1.6;
            margin-bottom: 25px;
        }}
        .button-container {{
            text-align: center;
            margin: 35px 0;
        }}
        .verify-button {{
            display: inline-block;
            padding: 14px 40px;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: #ffffff;
            text-decoration: none;
            border-radius: 6px;
            font-size: 16px;
            font-weight: 600;
        }}
        .alternative-link {{
            margin-top: 30px;
            padding: 20px;
            background-color: #f8f9fa;
            border-radius: 6px;
            border-{(isArabic ? "right" : "left")}: 4px solid #667eea;
        }}
        .alternative-link p {{
            font-size: 14px;
            color: #666666;
            margin-bottom: 10px;
        }}
        .link-text {{
            word-break: break-all;
            font-size: 13px;
            color: #667eea;
        }}
        .info-box {{
            background-color: #fff3cd;
            border-{(isArabic ? "right" : "left")}: 4px solid #ffc107;
            padding: 15px;
            border-radius: 6px;
            margin: 20px 0;
        }}
        .info-box p {{
            margin: 0;
            font-size: 14px;
            color: #856404;
        }}
        .security-note {{
            margin-top: 30px;
            padding: 15px;
            background-color: #e7f3ff;
            border-radius: 6px;
            font-size: 14px;
            color: #004085;
        }}
        .footer {{
            background-color: #f8f9fa;
            padding: 30px;
            text-align: center;
            border-top: 1px solid #e9ecef;
        }}
        .footer p {{
            margin: 5px 0;
            font-size: 14px;
            color: #6c757d;
        }}
    </style>
</head>
<body>
    <div style=""padding: 20px;"">
        <div class=""email-container"">
            <div class=""header"">
                <h1>{title}</h1>
            </div>
            <div class=""content"">
                <p class=""greeting"">{greeting}</p>
                <p class=""message"">{message}</p>
                <p class=""message"">{instruction}</p>
                <div class=""button-container"">
                    <a href=""{link}"" class=""verify-button"">{buttonText}</a>
                </div>
                {expirySection}
                {linkSection}
                {securitySection}
                <p class=""message"" style=""margin-top: 30px;"">{footer}</p>
            </div>
            <div class=""footer"">
                <p>© 2024 Takwin. {(isArabic ? "جميع الحقوق محفوظة." : "All rights reserved.")}</p>
            </div>
        </div>
    </div>
</body>
</html>";
        }
    }
}