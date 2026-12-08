using System;
using System.Collections.Generic;
using System.Text;

namespace RowerPogoda.Models;
public class City
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = "";
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}