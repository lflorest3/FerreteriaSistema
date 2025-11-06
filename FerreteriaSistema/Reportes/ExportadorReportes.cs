using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Linq;

namespace CapaPresentacion.Reportes
{
    /// <summary>
    /// Clase para exportar reportes a PDF y Excel
    /// </summary>
    public class ExportadorReportes
    {
        /// <summary>
        /// Exporta un DataTable a PDF
        /// </summary>
        public string ExportarAPDF(DataTable dt, string titulo, string nombreArchivo = null)
        {
            try
            {
                if (dt == null || dt.Rows.Count == 0)
                {
                    throw new Exception("No hay datos para exportar.");
                }

                string rutaReportes = Path.Combine(Application.StartupPath, "Reportes");
                if (!Directory.Exists(rutaReportes))
                {
                    Directory.CreateDirectory(rutaReportes);
                }

                if (string.IsNullOrEmpty(nombreArchivo))
                {
                    nombreArchivo = $"Reporte_{titulo}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
                }
                else
                {
                    nombreArchivo = $"{nombreArchivo}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
                }

                string rutaCompleta = Path.Combine(rutaReportes, nombreArchivo);

                Document documento = new Document(PageSize.A4.Rotate(), 30, 30, 30, 30);
                PdfWriter writer = PdfWriter.GetInstance(documento, new FileStream(rutaCompleta, FileMode.Create));
                documento.Open();

                // Título
                Font fuenteTitulo = new Font(Font.FontFamily.HELVETICA, 16, Font.BOLD);
                Paragraph tituloDoc = new Paragraph(new Phrase(titulo, fuenteTitulo));
                tituloDoc.Alignment = Element.ALIGN_CENTER;
                tituloDoc.SpacingAfter = 15;
                documento.Add(tituloDoc);

                // Fecha de generación
                Font fuenteFecha = new Font(Font.FontFamily.HELVETICA, 10, Font.ITALIC);
                Paragraph fecha = new Paragraph(new Phrase($"Fecha de Generación: {DateTime.Now:dd/MM/yyyy HH:mm}", fuenteFecha));
                fecha.Alignment = Element.ALIGN_RIGHT;
                fecha.SpacingAfter = 10;
                documento.Add(fecha);

                // Crear tabla
                PdfPTable tabla = new PdfPTable(dt.Columns.Count);
                tabla.WidthPercentage = 100;
                tabla.SetWidths(Enumerable.Repeat(1f, dt.Columns.Count).ToArray());

                // Encabezados
                Font fuenteEncabezado = new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD);
                foreach (DataColumn columna in dt.Columns)
                {
                    PdfPCell celda = new PdfPCell(new Phrase(columna.ColumnName, fuenteEncabezado));
                    celda.BackgroundColor = new BaseColor(200, 200, 200);
                    celda.HorizontalAlignment = Element.ALIGN_CENTER;
                    celda.Padding = 5;
                    tabla.AddCell(celda);
                }

                // Datos
                Font fuenteDatos = new Font(Font.FontFamily.HELVETICA, 9);
                foreach (DataRow fila in dt.Rows)
                {
                    foreach (DataColumn columna in dt.Columns)
                    {
                        string valor = fila[columna]?.ToString() ?? "";
                        PdfPCell celda = new PdfPCell(new Phrase(valor, fuenteDatos));
                        celda.Padding = 5;
                        tabla.AddCell(celda);
                    }
                }

                documento.Add(tabla);

                // Pie de página
                documento.Add(new Paragraph(" "));
                Font fuentePie = new Font(Font.FontFamily.HELVETICA, 8, Font.ITALIC);
                Paragraph pie = new Paragraph(new Phrase($"Total de registros: {dt.Rows.Count}", fuentePie));
                pie.Alignment = Element.ALIGN_RIGHT;
                documento.Add(pie);

                documento.Close();
                return rutaCompleta;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al exportar a PDF: " + ex.Message);
            }
        }

        /// <summary>
        /// Exporta un DataTable a Excel (CSV)
        /// </summary>
        public string ExportarAExcel(DataTable dt, string titulo, string nombreArchivo = null)
        {
            try
            {
                if (dt == null || dt.Rows.Count == 0)
                {
                    throw new Exception("No hay datos para exportar.");
                }

                string rutaReportes = Path.Combine(Application.StartupPath, "Reportes");
                if (!Directory.Exists(rutaReportes))
                {
                    Directory.CreateDirectory(rutaReportes);
                }

                if (string.IsNullOrEmpty(nombreArchivo))
                {
                    nombreArchivo = $"Reporte_{titulo}_{DateTime.Now:yyyyMMddHHmmss}.csv";
                }
                else
                {
                    nombreArchivo = $"{nombreArchivo}_{DateTime.Now:yyyyMMddHHmmss}.csv";
                }

                string rutaCompleta = Path.Combine(rutaReportes, nombreArchivo);

                using (StreamWriter sw = new StreamWriter(rutaCompleta, false, System.Text.Encoding.UTF8))
                {
                    // Agregar BOM para Excel
                    sw.Write('\ufeff');

                    // Título
                    sw.WriteLine(titulo);
                    sw.WriteLine($"Fecha de Generación: {DateTime.Now:dd/MM/yyyy HH:mm}");
                    sw.WriteLine();

                    // Encabezados
                    string[] encabezados = new string[dt.Columns.Count];
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        encabezados[i] = dt.Columns[i].ColumnName;
                    }
                    sw.WriteLine(string.Join(",", encabezados.Select(h => $"\"{h}\"")));

                    // Datos
                    foreach (DataRow fila in dt.Rows)
                    {
                        string[] valores = new string[dt.Columns.Count];
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            string valor = fila[dt.Columns[i]]?.ToString() ?? "";
                            // Escapar comillas y comas
                            valor = valor.Replace("\"", "\"\"");
                            if (valor.Contains(",") || valor.Contains("\"") || valor.Contains("\n"))
                            {
                                valor = $"\"{valor}\"";
                            }
                            valores[i] = valor;
                        }
                        sw.WriteLine(string.Join(",", valores));
                    }

                    // Pie de página
                    sw.WriteLine();
                    sw.WriteLine($"Total de registros: {dt.Rows.Count}");
                }

                return rutaCompleta;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al exportar a Excel: " + ex.Message);
            }
        }

        /// <summary>
        /// Abre la carpeta donde se guardó el archivo
        /// </summary>
        public void AbrirCarpeta(string rutaArchivo)
        {
            try
            {
                if (File.Exists(rutaArchivo))
                {
                    System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{rutaArchivo}\"");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir la carpeta: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}

