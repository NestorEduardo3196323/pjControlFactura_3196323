using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pjControlFactura_3196323
{
    public partial class Form1 : Form
    {
        // Variables globales para los totales finales
        int totalFacturas = 0;
        double acumuladoMonto = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Mostrar automáticamente la fecha de registro (Requisito 1 del PDF)
            lblFecha.Text = DateTime.Now.ToShortDateString();

            // Configuración básica del ListView para que se vea como la imagen
            lvFacturas.View = View.Details;
            lvFacturas.GridLines = true;
            lvFacturas.Columns.Add("NUM. FACTURA", 120);
            lvFacturas.Columns.Add("FECHA FACTURACION", 150);
            lvFacturas.Columns.Add("MONTO FACTURADO", 120);
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // 1. Captura de datos desde el formulario
            int num = int.Parse(txtNumFact.Text);
            DateTime fecha = DateTime.Parse(txtFechaFact.Text);
            double monto = double.Parse(txtMontoFact.Text);

            // 2. Creación del objeto usando el Constructor (Requisito 3 del PDF)
            // Formato: Clase Objeto = new MetodoConstructor(parametros);
            Factura objF = new Factura(num, fecha, monto);

            // 3. Mostrar datos en el ListView (Requisito 2 del PDF)
            ListViewItem fila = new ListViewItem(objF.NumFactura.ToString());
            fila.SubItems.Add(objF.FechaFacturacion.ToShortDateString());
            fila.SubItems.Add(objF.MontoFacturado.ToString("C2"));
            lvFacturas.Items.Add(fila);

            // 4. Cálculos finales (Requisito 4 del PDF)
            totalFacturas++;
            acumuladoMonto += objF.MontoFacturado;

            // Cálculo de comisión (usualmente 12% en estos ejercicios de la guía)
            double comision = acumuladoMonto * 0.12;

            // 5. Mostrar resultados en las etiquetas de abajo
            lblTotalFact.Text = totalFacturas.ToString();
            lblTotalSub.Text = acumuladoMonto.ToString("C2");
            lblComision.Text = comision.ToString("C2");

            // Limpieza rápida para la siguiente factura
            txtNumFact.Clear();
            txtFechaFact.Clear();
            txtMontoFact.Clear();
            txtNumFact.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            // Limpiar todo el formulario
            textBox1.Clear();
            txtNumFact.Clear();
            txtFechaFact.Clear();
            txtMontoFact.Clear();
            lvFacturas.Items.Clear();

            lblTotalFact.Text = "0";
            lblTotalSub.Text = "$0.00";
            lblComision.Text = "$0.00";

            totalFacturas = 0;
            acumuladoMonto = 0;
            textBox1.Focus();
        }
    }
}