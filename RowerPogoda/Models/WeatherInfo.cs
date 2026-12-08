using System;
using System.Collections.Generic;
using System.Text;

namespace RowerPogoda.Models;

public record WeatherInfo(double Temperature, double Precipitation, double WindSpeed);