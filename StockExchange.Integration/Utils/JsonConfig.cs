using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace StockExchange.Integration.Utils;

public static class JsonConfig
{
	public static JsonSerializerOptions jsonSerializerOptions()
	{
		var options = new JsonSerializerOptions();
		options.PropertyNameCaseInsensitive = true;
		options.Converters.Add(new JsonStringEnumConverter());
		return options;
	}
}
