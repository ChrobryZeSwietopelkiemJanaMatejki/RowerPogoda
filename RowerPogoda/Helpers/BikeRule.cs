using System;
using System.Collections.Generic;
using System.Text;

namespace RowerPogoda.Helpers;

// Reguła sprawdzająca, czy warunki pogodowe pozwalają na jazdę na rowerze
public static class BikeRule
{
    // Zwraca true, gdy opady są nie większe niż 0.1, wiatr nie przekracza maxWind, a temperatura to co najmniej 0°C
    public static bool CanRide(double precipitation, double windSpeed, double maxWind, double temperature)
        => precipitation <= 0.1 && windSpeed <= maxWind && temperature >= 0;
}