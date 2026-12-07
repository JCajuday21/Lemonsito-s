using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Model
{
	public class ConfigurationOptions
	{
		public const string Appsettings = "Appsettings";

		//public LoggingConfigurationOption Logging { get; set; } = default!;
		//public ConnectionStringsConfigurationOption ConnectionStrings { get; set; } = default!;
		//public ReportConfigurationOptions Report { get; set; } = default!;
		//public EmailConfigurationOption Email { get; set; } = default!;
		//public InvoiceEmailConfigurationOption InvoiceEmail { get; set; } = default!;
		//public EmailTemplatesConfigurationOption EmailTemplates { get; set; } = default!;
		//public UploadFileConfigurationOption UploadFile { get; set; } = default!;
		//public PrintingEngineConfigurationOption PrintingEngine { get; set; } = default!;
		//public URLsConfigurationOption URLs { get; set; } = default!;
		//public APIConfigurationOption API { get; set; } = default!;
		//public DellwoodDocsOption DellwoodDocs { get; set; } = default!;

		public string AllowedHosts { get; set; } = string.Empty;
		public string ConnectionString { get; set; } = string.Empty;

		public string JwtSecurityKey { get; set; } = string.Empty;
		public string JwtIssuer { get; set; } = string.Empty;
		public string JwtAudience { get; set; } = string.Empty;
		public string JwtExpiryInMinutes { get; set; } = string.Empty;

	}
}
