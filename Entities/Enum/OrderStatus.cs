using System;
using System.Collections.Generic;
using System.Text;

namespace ProductOrdem.Entities.Enum
{
    enum OrderStatus : int
    {
        pendding_payment = 0,
        processing = 1,
        shipped = 2,
        delivered = 3
    }
}
