using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backend.Contracts;

public record WeatherForecastDto(DateOnly Date, int TemperatureC, string? Summary);
