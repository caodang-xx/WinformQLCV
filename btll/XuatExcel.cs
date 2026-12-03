using System;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel; 

namespace btll
{
    public static class XuatExcel
    {
        public static void Export(DataGridView dgv, string tenSheet, string tenTieuDe)
        {
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
               
                Excel.Application excelApp = new Excel.Application();
                excelApp.Visible = true; 

                
                Excel.Workbook workbook = excelApp.Workbooks.Add(Type.Missing);
                Excel.Worksheet worksheet = (Excel.Worksheet)workbook.ActiveSheet;
                worksheet.Name = tenSheet; 

                
                Excel.Range head = worksheet.Range[worksheet.Cells[1, 1], worksheet.Cells[1, dgv.Columns.Count]];
                head.Merge();
                head.Value = tenTieuDe.ToUpper();
                head.Font.Size = 18;
                head.Font.Bold = true;
                head.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    worksheet.Cells[3, i + 1] = dgv.Columns[i].HeaderText;

                    
                    Excel.Range cell = worksheet.Cells[3, i + 1];
                    cell.Font.Bold = true;
                    cell.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    cell.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightYellow);
                }

               
                for (int i = 0; i < dgv.Rows.Count; i++) 
                {
                    for (int j = 0; j < dgv.Columns.Count; j++) 
                    {
                        
                        if (dgv.Rows[i].Cells[j].Value != null)
                        {
                            worksheet.Cells[i + 4, j + 1] = dgv.Rows[i].Cells[j].Value.ToString();
                        }

                        
                        Excel.Range cell = worksheet.Cells[i + 4, j + 1];
                        cell.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    }
                }

               
                worksheet.Columns.AutoFit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message);
            }
        }
    }
}