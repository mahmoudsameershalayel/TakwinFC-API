using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace TakwinFC.Infrastructure.Extensions
{
    public class LocalizationService
    {
        private readonly IStringLocalizer _localizer;

        public LocalizationService(IStringLocalizerFactory localizerFactory)
        {
            // This can be changed to any custom resource
            _localizer = localizerFactory.Create("Message", "TakwinFC.Infrastructure");
        }

        public string GetLocalizedString(string key)
        {
            return _localizer[key];
        }

        public string GetLocalizedString(string key, params object[] args)
        {
            return _localizer[key, args];
        }
    }
}
