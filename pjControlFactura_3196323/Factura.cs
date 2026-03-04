using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pjControlFactura_3196323
{
    public class Factura
    {
        // Atributos (como en el ejemplo de la clase Pago del PDF)
        private int numFactura;
        private DateTime fechaFacturacion;
        private double montoFacturado;

        // Método Constructor con 3 parámetros (Página 3 del PDF)
        public Factura(int numFactura, DateTime fechaFacturacion, double montoFacturado)
        {
            this.numFactura = numFactura;
            this.fechaFacturacion = fechaFacturacion;
            this.montoFacturado = montoFacturado;
        }

        // Propiedades para acceder a los datos (Encapsulamiento)
        public int NumFactura => numFactura;
        public DateTime FechaFacturacion => fechaFacturacion;
        public double MontoFacturado => montoFacturado;
    }
}