using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_12_OOP03
{
    internal class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movie, decimal price, bool is3D)
            : base(movie, price)
        {
            Is3D = is3D;

            if (Is3D)
                Price += 30;
        }

        public override string ToString()
        {
            string mode = Is3D ? "Yes" : "No";

            return base.ToString() + $" | IMAX 3D: {mode}";
        }
    }
}
