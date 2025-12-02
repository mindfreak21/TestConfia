using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Core.Configuration
{
    public class JwtOptions
    {
        public const string SectionName = "JwtConfig";
        public string Secret { get; set; } = string.Empty; 
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
    }
}
