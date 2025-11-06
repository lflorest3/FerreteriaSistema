using System;
using System.IO;
using System.Data;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CapaDatos;
using CapaEntidades;

namespace CapaPresentacion.Comprobantes
{
    /// <summary>
    /// Clase para generar comprobantes PDF usando iTextSharp
    /// </summary>
    public class GeneradorComprobantes
    {
        private string rutaComprobantes = Path.Combine(Application.StartupPath, "Comprobantes");

        public GeneradorComprobantes()
        {
            if (!Directory.Exists(rutaComprobantes))
            {
                Directory.CreateDirectory(rutaComprobantes);
            }
        }

        /// <summary>
        /// Genera comprobante de venta en PDF
        /// </summary>
        public string GenerarComprobanteVenta(int codVenta)
        {
            try
            {
                CD_Venta cdVenta = new CD_Venta();
                CD_Cliente cdCliente = new CD_Cliente();
                CD_Sucursal cdSucursal = new CD_Sucursal();
                CD_DetalleVenta cdDetalleVenta = new CD_DetalleVenta();

                EVenta venta = cdVenta.BuscarPorId(codVenta);
                if (venta == null) throw new Exception("Venta no encontrada.");

                ECliente cliente = cdCliente.BuscarPorId(venta.Cod_Cliente);
                ESucursal sucursal = cdSucursal.BuscarPorId(venta.Cod_Sucursal);
                DataTable dtDetalles = cdDetalleVenta.ListarPorVenta(codVenta);

                string nombreArchivo = Path.Combine(rutaComprobantes, $"ComprobanteVenta_{codVenta}_{DateTime.Now:yyyyMMddHHmmss}.pdf");
                Document documento = new Document(PageSize.A4, 50, 50, 50, 50);
                PdfWriter writer = PdfWriter.GetInstance(documento, new FileStream(nombreArchivo, FileMode.Create));
                documento.Open();

                Font fuenteTitulo = new Font(Font.FontFamily.HELVETICA, 18, Font.BOLD);
                Paragraph titulo = new Paragraph(new Phrase("COMPROBANTE DE VENTA", fuenteTitulo));
                titulo.Alignment = Element.ALIGN_CENTER;
                titulo.SpacingAfter = 20;
                documento.Add(titulo);

                Font fuenteNormal = new Font(Font.FontFamily.HELVETICA, 10);
                documento.Add(new Paragraph(new Phrase($"Número de Venta: {codVenta}", fuenteNormal)));
                documento.Add(new Paragraph(new Phrase($"Fecha: {venta.Fecha_Venta:dd/MM/yyyy HH:mm}", fuenteNormal)));
                documento.Add(new Paragraph(new Phrase($"Sucursal: {sucursal.Nombre_Sucursal}", fuenteNormal)));
                documento.Add(new Paragraph(" "));

                Font fuenteSubtitulo = new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD);
                Paragraph clienteInfo = new Paragraph(new Phrase("DATOS DEL CLIENTE", fuenteSubtitulo));
                clienteInfo.SpacingAfter = 10;
                documento.Add(clienteInfo);
                documento.Add(new Paragraph(new Phrase($"Nombre: {cliente.Nombres}", fuenteNormal)));
                documento.Add(new Paragraph(new Phrase($"NIT: {cliente.Nit}", fuenteNormal)));
                documento.Add(new Paragraph(new Phrase($"Dirección: {cliente.Direccion}", fuenteNormal)));
                documento.Add(new Paragraph(" "));

                PdfPTable tabla = new PdfPTable(6);
                tabla.WidthPercentage = 100;
                tabla.SetWidths(new float[] { 3f, 4f, 2f, 2f, 2f, 2f });

                tabla.AddCell(new PdfPCell(new Phrase("Cantidad", new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD))) { BackgroundColor = BaseColor.LIGHT_GRAY });
                tabla.AddCell(new PdfPCell(new Phrase("Material", new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD))) { BackgroundColor = BaseColor.LIGHT_GRAY });
                tabla.AddCell(new PdfPCell(new Phrase("Precio Unit.", new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD))) { BackgroundColor = BaseColor.LIGHT_GRAY });
                tabla.AddCell(new PdfPCell(new Phrase("Descuento", new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD))) { BackgroundColor = BaseColor.LIGHT_GRAY });
                tabla.AddCell(new PdfPCell(new Phrase("Impuesto", new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD))) { BackgroundColor = BaseColor.LIGHT_GRAY });
                tabla.AddCell(new PdfPCell(new Phrase("Total", new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD))) { BackgroundColor = BaseColor.LIGHT_GRAY });

                foreach (DataRow row in dtDetalles.Rows)
                {
                    tabla.AddCell(new Phrase(row["Cantidad"].ToString(), new Font(Font.FontFamily.HELVETICA, 9)));
                    tabla.AddCell(new Phrase(row["Nombre_Material"].ToString(), new Font(Font.FontFamily.HELVETICA, 9)));
                    tabla.AddCell(new Phrase(Convert.ToDecimal(row["Precio_Unitario"]).ToString("N2"), new Font(Font.FontFamily.HELVETICA, 9)));
                    tabla.AddCell(new Phrase(Convert.ToDecimal(row["Descuento"]).ToString("N2"), new Font(Font.FontFamily.HELVETICA, 9)));
                    tabla.AddCell(new Phrase(Convert.ToDecimal(row["Impuesto"]).ToString("N2"), new Font(Font.FontFamily.HELVETICA, 9)));
                    tabla.AddCell(new Phrase(Convert.ToDecimal(row["Total"]).ToString("N2"), new Font(Font.FontFamily.HELVETICA, 9)));
                }

                documento.Add(tabla);
                documento.Add(new Paragraph(" "));

                Font fuenteTotal = new Font(Font.FontFamily.HELVETICA, 14, Font.BOLD);
                Paragraph total = new Paragraph(new Phrase($"TOTAL: Q {venta.Total_Venta:N2}", fuenteTotal));
                total.Alignment = Element.ALIGN_RIGHT;
                total.SpacingBefore = 10;
                documento.Add(total);

                documento.Add(new Paragraph(new Phrase($"Método de Pago: {venta.Metodo_Pago}", fuenteNormal)));
                documento.Add(new Paragraph(" "));
                Font fuenteFecha = new Font(Font.FontFamily.HELVETICA, 8, Font.ITALIC);
                documento.Add(new Paragraph(new Phrase($"Fecha de Impresión: {DateTime.Now:dd/MM/yyyy HH:mm}", fuenteFecha)));

                documento.Close();
                return nombreArchivo;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar comprobante de venta: " + ex.Message);
            }
        }

        /// <summary>
        /// Genera comprobante de envío en PDF
        /// </summary>
        public string GenerarComprobanteEnvio(int codEnvio)
        {
            try
            {
                CD_Envio cdEnvio = new CD_Envio();
                CD_Venta cdVenta = new CD_Venta();
                CD_Cliente cdCliente = new CD_Cliente();
                CD_DetalleEnvio cdDetalleEnvio = new CD_DetalleEnvio();

                EEnvio envio = cdEnvio.BuscarPorId(codEnvio);
                if (envio == null) throw new Exception("Envío no encontrado.");

                EVenta venta = cdVenta.BuscarPorId(envio.Cod_Venta);
                ECliente cliente = cdCliente.BuscarPorId(venta.Cod_Cliente);
                DataTable dtDetalles = cdDetalleEnvio.ListarPorEnvio(codEnvio);

                string nombreArchivo = Path.Combine(rutaComprobantes, $"ComprobanteEnvio_{codEnvio}_{DateTime.Now:yyyyMMddHHmmss}.pdf");
                Document documento = new Document(PageSize.A4, 50, 50, 50, 50);
                PdfWriter writer = PdfWriter.GetInstance(documento, new FileStream(nombreArchivo, FileMode.Create));
                documento.Open();

                Font fuenteTitulo = new Font(Font.FontFamily.HELVETICA, 18, Font.BOLD);
                Paragraph titulo = new Paragraph(new Phrase("COMPROBANTE DE ENVÍO", fuenteTitulo));
                titulo.Alignment = Element.ALIGN_CENTER;
                titulo.SpacingAfter = 20;
                documento.Add(titulo);

                Font fuenteNormal = new Font(Font.FontFamily.HELVETICA, 10);
                documento.Add(new Paragraph(new Phrase($"Número de Envío: {codEnvio}", fuenteNormal)));
                documento.Add(new Paragraph(new Phrase($"Fecha de Envío: {envio.Fecha_Envio:dd/MM/yyyy HH:mm}", fuenteNormal)));
                documento.Add(new Paragraph(new Phrase($"Venta Relacionada: {envio.Cod_Venta}", fuenteNormal)));
                documento.Add(new Paragraph(new Phrase($"Cliente: {cliente.Nombres}", fuenteNormal)));
                documento.Add(new Paragraph(new Phrase($"Dirección de Envío: {envio.Direccion_Envio}", fuenteNormal)));
                documento.Add(new Paragraph(new Phrase($"Vehículo Asignado: {envio.Vehiculo_Asignado}", fuenteNormal)));
                documento.Add(new Paragraph(new Phrase($"Estado: {envio.Estado}", fuenteNormal)));
                documento.Add(new Paragraph(" "));

                PdfPTable tabla = new PdfPTable(4);
                tabla.WidthPercentage = 100;
                tabla.SetWidths(new float[] { 3f, 4f, 2f, 2f });

                tabla.AddCell(new PdfPCell(new Phrase("Cantidad", new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD))) { BackgroundColor = BaseColor.LIGHT_GRAY });
                tabla.AddCell(new PdfPCell(new Phrase("Material", new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD))) { BackgroundColor = BaseColor.LIGHT_GRAY });
                tabla.AddCell(new PdfPCell(new Phrase("Costo Unit.", new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD))) { BackgroundColor = BaseColor.LIGHT_GRAY });
                tabla.AddCell(new PdfPCell(new Phrase("Costo Total", new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD))) { BackgroundColor = BaseColor.LIGHT_GRAY });

                foreach (DataRow row in dtDetalles.Rows)
                {
                    tabla.AddCell(new Phrase(row["Cantidad"].ToString(), new Font(Font.FontFamily.HELVETICA, 9)));
                    tabla.AddCell(new Phrase(row["Nombre_Material"].ToString(), new Font(Font.FontFamily.HELVETICA, 9)));
                    tabla.AddCell(new Phrase(Convert.ToDecimal(row["Costo_Unitario"]).ToString("N2"), new Font(Font.FontFamily.HELVETICA, 9)));
                    tabla.AddCell(new Phrase(Convert.ToDecimal(row["Costo_Total"]).ToString("N2"), new Font(Font.FontFamily.HELVETICA, 9)));
                }

                documento.Add(tabla);
                documento.Add(new Paragraph(" "));

                Font fuenteTotal = new Font(Font.FontFamily.HELVETICA, 14, Font.BOLD);
                Paragraph costoTotal = new Paragraph(new Phrase($"COSTO TOTAL DE ENVÍO: Q {envio.Costo_Envio:N2}", fuenteTotal));
                costoTotal.Alignment = Element.ALIGN_RIGHT;
                costoTotal.SpacingBefore = 10;
                documento.Add(costoTotal);

                documento.Close();
                return nombreArchivo;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar comprobante de envío: " + ex.Message);
            }
        }

        /// <summary>
        /// Genera comprobante de pago de empleado en PDF
        /// </summary>
        public string GenerarComprobantePagoEmpleado(int codPagoEmpleado)
        {
            try
            {
                CD_PagoEmpleado cdPagoEmpleado = new CD_PagoEmpleado();
                CD_Empleado cdEmpleado = new CD_Empleado();

                EPagoEmpleado pago = cdPagoEmpleado.BuscarPorId(codPagoEmpleado);
                if (pago == null) throw new Exception("Pago no encontrado.");

                EEmpleado empleado = cdEmpleado.BuscarPorId(pago.Cod_Empleado);

                string nombreArchivo = Path.Combine(rutaComprobantes, $"ComprobantePagoEmpleado_{codPagoEmpleado}_{DateTime.Now:yyyyMMddHHmmss}.pdf");
                Document documento = new Document(PageSize.A4, 50, 50, 50, 50);
                PdfWriter writer = PdfWriter.GetInstance(documento, new FileStream(nombreArchivo, FileMode.Create));
                documento.Open();

                Font fuenteTitulo = new Font(Font.FontFamily.HELVETICA, 18, Font.BOLD);
                Paragraph titulo = new Paragraph(new Phrase("COMPROBANTE DE PAGO DE EMPLEADO", fuenteTitulo));
                titulo.Alignment = Element.ALIGN_CENTER;
                titulo.SpacingAfter = 20;
                documento.Add(titulo);

                Font fuenteNormal = new Font(Font.FontFamily.HELVETICA, 10);
                documento.Add(new Paragraph(new Phrase($"Número de Pago: {codPagoEmpleado}", fuenteNormal)));
                documento.Add(new Paragraph(new Phrase($"Fecha: {pago.Fecha:dd/MM/yyyy}", fuenteNormal)));
                documento.Add(new Paragraph(new Phrase($"Período: {pago.Mes:00}/{pago.Año}", fuenteNormal)));
                documento.Add(new Paragraph(" "));

                Font fuenteSubtitulo = new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD);
                documento.Add(new Paragraph(new Phrase("DATOS DEL EMPLEADO", fuenteSubtitulo)));
                documento.Add(new Paragraph(new Phrase($"Nombre: {empleado.Nombres}", fuenteNormal)));
                documento.Add(new Paragraph(new Phrase($"Cargo: {empleado.Cargo}", fuenteNormal)));
                documento.Add(new Paragraph(" "));

                PdfPTable tabla = new PdfPTable(2);
                tabla.WidthPercentage = 100;
                tabla.SetWidths(new float[] { 3f, 2f });

                tabla.AddCell(new PdfPCell(new Phrase("Concepto", new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD))) { BackgroundColor = BaseColor.LIGHT_GRAY });
                tabla.AddCell(new PdfPCell(new Phrase("Monto", new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD))) { BackgroundColor = BaseColor.LIGHT_GRAY });

                tabla.AddCell(new Phrase("Salario Base", new Font(Font.FontFamily.HELVETICA, 9)));
                tabla.AddCell(new Phrase(pago.Salario_Base.ToString("N2"), new Font(Font.FontFamily.HELVETICA, 9)));

                tabla.AddCell(new Phrase("Horas Extras", new Font(Font.FontFamily.HELVETICA, 9)));
                tabla.AddCell(new Phrase(pago.Horas_Extras.ToString("N2"), new Font(Font.FontFamily.HELVETICA, 9)));

                tabla.AddCell(new Phrase("Bonos", new Font(Font.FontFamily.HELVETICA, 9)));
                tabla.AddCell(new Phrase(pago.Bonos.ToString("N2"), new Font(Font.FontFamily.HELVETICA, 9)));

                tabla.AddCell(new Phrase("Descuentos", new Font(Font.FontFamily.HELVETICA, 9)));
                tabla.AddCell(new Phrase("-" + pago.Descuentos.ToString("N2"), new Font(Font.FontFamily.HELVETICA, 9)));

                documento.Add(tabla);
                documento.Add(new Paragraph(" "));

                Font fuenteTotal = new Font(Font.FontFamily.HELVETICA, 14, Font.BOLD);
                Paragraph pagoTotal = new Paragraph(new Phrase($"PAGO TOTAL: Q {pago.Pago_Total:N2}", fuenteTotal));
                pagoTotal.Alignment = Element.ALIGN_RIGHT;
                pagoTotal.SpacingBefore = 10;
                documento.Add(pagoTotal);

                documento.Close();
                return nombreArchivo;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar comprobante de pago: " + ex.Message);
            }
        }
    }
}
