using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nalan.Framework.Rbac.Domain.Shared.Options
{
    public class JwtOptions
    {
        public string Issuer { get; set; } = "nalan.local";

        public string Audience { get; set; } = "https//nalan.local";

        public string SecurityKey { get; set; } = "892u4j1803qj23jro0fjkf8bmsdf9nb9mf92834u23jdf923jrnmvasbceqwt347562tgdhdnsv9wevbnop";

        public long ExpiresMinuteTime { get; set; } = 120;
    }
}
