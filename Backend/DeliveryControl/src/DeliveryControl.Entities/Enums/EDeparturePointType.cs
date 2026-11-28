using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace DeliveryControl.Entities.Enums
{
    public enum EDeparturePointType
    {
        [Description("Centro de Distribuição")]
        DistribuitionCenter = 1,
        
        [Description("Agência")]
        Agency = 2,
    }
}