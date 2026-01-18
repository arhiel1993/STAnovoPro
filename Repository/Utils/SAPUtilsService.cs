using CsvHelper.Configuration;
using SAPbobsCOM;
using STAnovoPro.Models;
using System.Xml.Linq;

namespace STAnovoPro.Repository.Utils
{
    public class SAPUtilsService : ISAPUtilsService
    {
        public async Task<List<SAPAreaModel>> GetAreas(Company company)
        {
            List<SAPAreaModel> areas = new();
            SAPbobsCOM.Recordset oRecordSet = (SAPbobsCOM.Recordset)company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            oRecordSet.DoQuery($"Select Code, Name, U_LISTAPRECIO, U_DEP_REPUESTOS from [@AREAS] Where Code Like '%LINEA%' and U_HABILITADO = 'S'");
            if (oRecordSet.Fields.Count > 0)
            {
                while (oRecordSet.EoF == false)
                {
                    areas.Add(new SAPAreaModel()
                    {
                        Code = oRecordSet.Fields.Item("Code").Value.ToString(),
                        Name = oRecordSet.Fields.Item("Name").Value.ToString(),
                        U_DEP_REPUESTOS = oRecordSet.Fields.Item("U_DEP_REPUESTOS").Value.ToString(),
                        U_LISTAPRECIO = Convert.ToInt32(oRecordSet.Fields.Item("U_LISTAPRECIO").Value),
                    });


                    oRecordSet.MoveNext();
                }

            }
            return await Task.FromResult(areas);
        }

        public async Task<List<SAPArticulosModelLB>> GetArticulosLB(Company company, string codTerminal)
        {
            List<SAPArticulosModelLB> articulos = new();
            SAPbobsCOM.Recordset oRecordSet = (SAPbobsCOM.Recordset)company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            oRecordSet.DoQuery($@"SELECT  distinct t0.ItemCode, t1.ItemName, 0 AS 'Quantity', CAST((t0.OnHand - t0.IsCommited) AS numeric(18,0)) AS 'OnHand', ISNULL(CAST(t2.Price AS numeric(18,0)),0) AS 'Price', ISNULL(t1.U_NIVEL, 0) AS 'Level', t3.U_SEGMENTACION AS 'Segmentation', t1.ItmsGrpCod, t4.ItmsGrpNam, t3.Code AS 'TerminalCode', t3.Name AS 'TerminalName'
	                            FROM OITW t0
	                            INNER JOIN OITM t1 ON t1.ItemCode = t0.ItemCode
	                            INNER JOIN ITM1 t2 ON t2.ItemCode = t0.ItemCode AND t2.PriceList = 16
	                            INNER JOIN [@TERMINALES] t3 ON t3.Code = t1.U_CATEGORIA
	                            INNER JOIN OITB t4 ON t4.ItmsGrpCod = t1.ItmsGrpCod
	                            INNER JOIN dbo.Split('127,', ',')  t5 ON RTRIM(LTRIM(t5.Data)) = t4.ItmsGrpCod
	                            WHERE	    t3.Code = '{codTerminal}' AND
											t0.WhsCode = 'ASU25' AND
	                            			t1.frozenFor = 'N' AND
	                            			t1.U_SEGMENTACION = 4
	                            ORDER BY	t1.ItemName ASC");
            if (oRecordSet.Fields.Count > 0)
            {
                while (oRecordSet.EoF == false)
                {
                    articulos.Add(new SAPArticulosModelLB()
                    {

                        ItemCode = oRecordSet.Fields.Item("ItemCode").Value.ToString(),
                        ItemName = oRecordSet.Fields.Item("ItemName").Value.ToString(),
                        ItmsGrpCod = Convert.ToInt32(oRecordSet.Fields.Item("ItmsGrpCod").Value),
                        ItmsGrpNam = oRecordSet.Fields.Item("ItmsGrpNam").Value.ToString(),
                        Level = Convert.ToInt32(oRecordSet.Fields.Item("Level").Value),
                        OnHand = Convert.ToDouble(oRecordSet.Fields.Item("OnHand").Value),
                        Price = Convert.ToDouble(oRecordSet.Fields.Item("Price").Value),
                        Quantity = Convert.ToDouble(oRecordSet.Fields.Item("Quantity").Value),
                        Segmentation = Convert.ToInt32(oRecordSet.Fields.Item("Segmentation").Value),
                        TerminalCode = oRecordSet.Fields.Item("TerminalCode").Value.ToString(),
                        TerminalName = oRecordSet.Fields.Item("TerminalName").Value.ToString()

                    });
                    oRecordSet.MoveNext();
                }
            }
            return await Task.FromResult(articulos);

        }

        public async Task<List<SAPArticulosModelLB>> GetManoDeObraLB(Company company, string codTerminal)
        {
            List<SAPArticulosModelLB> articulos = new();
            SAPbobsCOM.Recordset oRecordSet = (SAPbobsCOM.Recordset)company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            oRecordSet.DoQuery($@"SELECT  distinct t0.ItemCode, t1.ItemName, 0 AS 'Quantity', CAST((t0.OnHand - t0.IsCommited) AS numeric(18,0)) AS 'OnHand', ISNULL(CAST(t2.Price AS numeric(18,0)),0) AS 'Price', ISNULL(t1.U_NIVEL, 0) AS 'Level', t1.U_SEGMENTACION AS 'Segmentation', t1.ItmsGrpCod, t4.ItmsGrpNam, '' AS 'TerminalCode', '' AS 'TerminalName'
	                            FROM OITW t0
	                            INNER JOIN OITM t1 ON t1.ItemCode = t0.ItemCode
	                            INNER JOIN ITM1 t2 ON t2.ItemCode = t0.ItemCode AND t2.PriceList = 16
	                            INNER JOIN OITB t4 ON t4.ItmsGrpCod = t1.ItmsGrpCod
	                            INNER JOIN dbo.Split('113,118,', ',')  t5 ON RTRIM(LTRIM(t5.Data)) = t4.ItmsGrpCod
	                            WHERE	    t0.WhsCode = 'ASU25' AND
	                            			t1.frozenFor = 'N' AND
	                            			t1.U_SEGMENTACION = 4
	                            ORDER BY	t1.ItemName ASC");
            if (oRecordSet.Fields.Count > 0)
            {
                while (oRecordSet.EoF == false)
                {
                    articulos.Add(new SAPArticulosModelLB()
                    {

                        ItemCode = oRecordSet.Fields.Item("ItemCode").Value.ToString(),
                        ItemName = oRecordSet.Fields.Item("ItemName").Value.ToString(),
                        ItmsGrpCod = Convert.ToInt32(oRecordSet.Fields.Item("ItmsGrpCod").Value),
                        ItmsGrpNam = oRecordSet.Fields.Item("ItmsGrpNam").Value.ToString(),
                        Level = Convert.ToInt32(oRecordSet.Fields.Item("Level").Value),
                        OnHand = Convert.ToDouble(oRecordSet.Fields.Item("OnHand").Value),
                        Price = Convert.ToDouble(oRecordSet.Fields.Item("Price").Value),
                        Quantity = Convert.ToDouble(oRecordSet.Fields.Item("Quantity").Value),
                        Segmentation = Convert.ToInt32(oRecordSet.Fields.Item("Segmentation").Value),
                        TerminalCode = oRecordSet.Fields.Item("TerminalCode").Value.ToString(),
                        TerminalName = oRecordSet.Fields.Item("TerminalName").Value.ToString()

                    });
                    oRecordSet.MoveNext();
                }
            }
            return await Task.FromResult(articulos);

        }


        public async Task<List<ArticuloPendienteDeDevolucion>> GetArticulosPendientesDeDevolucion(Company company, string nroOT)
        {
            List<ArticuloPendienteDeDevolucion> _articulos = new();
            SAPbobsCOM.Recordset oRecordSet = (SAPbobsCOM.Recordset)company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

            // Query logic:
            // 1. Get exact total quantity transferred per item for this OT (Source: OWTR)
            // 2. Get exact total quantity consumed/budgeted per item for this OT (Source: OQUT)
            // 3. Subtract Consumed from Transferred. If > 0, return as pending return.
            // This ensures both partially used items AND completely unused items (not in budget) are returned.

            string query = $@"
                SELECT 
                    T.ItemCode as 'CodigoArticulo', 
                    T.Dscription as 'Descripcion', 
                    (T.QtyTransferred - ISNULL(C.QtyConsumed, 0)) as 'CantidadRestante'
                FROM 
                (
                    SELECT W1.ItemCode, W1.Dscription, SUM(W1.Quantity) as QtyTransferred
                    FROM OWTR W
                    INNER JOIN WTR1 W1 ON W.DocEntry = W1.DocEntry
                    WHERE W.U_OT = '{nroOT}'
                    GROUP BY W1.ItemCode, W1.Dscription
                ) T
                LEFT JOIN 
                (
                    SELECT Q1.ItemCode, SUM(Q1.Quantity) as QtyConsumed
                    FROM OQUT Q
                    INNER JOIN QUT1 Q1 ON Q.DocEntry = Q1.DocEntry
                    WHERE Q.U_OT = '{nroOT}'
                    GROUP BY Q1.ItemCode
                ) C ON T.ItemCode = C.ItemCode
                WHERE (T.QtyTransferred - ISNULL(C.QtyConsumed, 0)) > 0
            ";

            oRecordSet.DoQuery(query);

            if (oRecordSet.Fields.Count > 0)
            {
                while (oRecordSet.EoF == false)
                {
                    _articulos.Add(new ArticuloPendienteDeDevolucion()
                    {
                        CantidadRestante = Convert.ToDouble(oRecordSet.Fields.Item("CantidadRestante").Value),
                        CodigoArticulo = oRecordSet.Fields.Item("CodigoArticulo").Value.ToString(),
                        Descripcion = oRecordSet.Fields.Item("Descripcion").Value.ToString(),
                    });
                    oRecordSet.MoveNext();
                }
            }
            return await Task.FromResult(_articulos);
        }

        public async Task<List<SAPOTERModel>> GetCiudades(Company company)
        {
            List<SAPOTERModel> ciudades = new();
            SAPbobsCOM.Recordset oRecordSet = (SAPbobsCOM.Recordset)company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            oRecordSet.DoQuery($"select territryID, descript from OTER where inactive = 'N' and territryID not in (-2)");
            if (oRecordSet.Fields.Count > 0)
            {
                while (oRecordSet.EoF == false)
                {
                    ciudades.Add(new SAPOTERModel()
                    {
                        territryID = Convert.ToInt32(oRecordSet.Fields.Item("territryID").Value),
                        descript = oRecordSet.Fields.Item("descript").Value.ToString(),
                    });
                    oRecordSet.MoveNext();
                }

            }
            return await Task.FromResult(ciudades);
        }

        public async Task<List<SAPEstadoReparacionModel>> GetEstadosReparacion(Company company)
        {
            List<SAPEstadoReparacionModel> estados = new();
            SAPbobsCOM.Recordset oRecordSet = (SAPbobsCOM.Recordset)company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            oRecordSet.DoQuery($"SELECT Code, Name FROM [@ESTADO_REPARACION] where U_GRUPO = 'LB' and U_activo = 'S'");
            if (oRecordSet.Fields.Count > 0)
            {
                while (oRecordSet.EoF == false)
                {
                    estados.Add(new SAPEstadoReparacionModel()
                    {
                        Code = oRecordSet.Fields.Item("Code").Value.ToString(),
                        Name = oRecordSet.Fields.Item("Name").Value.ToString(),
                    });
                    oRecordSet.MoveNext();
                }

            }
            return await Task.FromResult(estados);
        }
        public async Task<List<SAPGarantia>> GetGarantias(Company company)
        {
            List<SAPGarantia> garantias = new();
            SAPbobsCOM.Recordset oRecordSet = (SAPbobsCOM.Recordset)company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            oRecordSet.DoQuery($@"Select Code, Name, U_COD_PROVEEDOR from ""@GARANTIAS"" Where U_MOSTRAREN IN (3,2) and U_activo = 'S'");
            if (oRecordSet.Fields.Count > 0)
            {
                while (oRecordSet.EoF == false)
                {
                    garantias.Add(new SAPGarantia()
                    {
                        Code = oRecordSet.Fields.Item("Code").Value.ToString(),
                        Name = oRecordSet.Fields.Item("Name").Value.ToString(),
                        U_COD_PROVEEDOR = oRecordSet.Fields.Item("U_COD_PROVEEDOR").Value is null ? "" : oRecordSet.Fields.Item("U_COD_PROVEEDOR").Value.ToString(),
                    });
                    oRecordSet.MoveNext();
                }

            }
            return await Task.FromResult(garantias);
        }

        public async Task<bool> GetPendienteDevolucionDeRepuestos(Company company, string nroOT)
        {
            SAPbobsCOM.Recordset oRecordSet = (SAPbobsCOM.Recordset)company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            //oRecordSet.DoQuery(@$"select COUNT(ItemCode) as 'Cantidad' from OQUT 
            //                        INNER JOIN QUT1 on OQUT.DocEntry = QUT1.DocEntry
            //                        where U_OT = '{nroOT}' 
            //                        and ItemCode not in (Select ItemCode from OWTR 
            //                        INNER JOIN WTR1 on OWTR.DocEntry = WTR1.DocEntry and OWTR.U_OT = '{nroOT}' and (WTR1.Quantity - QUT1.Quantity) >0 )");

            oRecordSet.DoQuery($@"SELECT COUNT(*) as Cantidad  FROM OITW 
                                  INNER JOIN WTR1 on  OITW.ItemCode = WTR1.ItemCode 
                                  INNER JOIN OWTR on  WTR1.DocEntry = OWTR.DocEntry 
                                  WHERE  OWTR.U_OT = '{nroOT}' and OWTR.ToWhsCode = OITW.WhsCode and OITW.OnHand > 0");


            if (oRecordSet.Fields.Count > 0)
            {
                if (Convert.ToInt32(oRecordSet.Fields.Item("Cantidad").Value.ToString()) > 0)
                {
                    return await Task.FromResult(true);
                }
            }
            return await Task.FromResult(false);
        }

        public async Task<List<SAPResolucioneModel>> GetResoluciones(Company company)
        {
            List<SAPResolucioneModel> resoluciones = new();
            SAPbobsCOM.Recordset oRecordSet = (SAPbobsCOM.Recordset)company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            oRecordSet.DoQuery(@$"Select Code, Name from [@RESOLUCIONES] where U_GRUPO = 'LB' and U_ACTIVO = 'S'");
            if (oRecordSet.Fields.Count > 0)
            {
                while (oRecordSet.EoF == false)
                {
                    resoluciones.Add(new SAPResolucioneModel()
                    {
                        Code = oRecordSet.Fields.Item("Code").Value.ToString(),
                        Name = oRecordSet.Fields.Item("Name").Value.ToString()
                    });
                    oRecordSet.MoveNext();
                }
            }

            return await Task.FromResult(resoluciones);
        }

        public async Task<List<SAPTecnicoModel>> GetTecnicos(Company company)
        {
            List<SAPTecnicoModel> tecnicos = new();
            SAPbobsCOM.Recordset oRecordSet = (SAPbobsCOM.Recordset)company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            oRecordSet.DoQuery(@$"select WhsCode, WhsName, USERID, USER_CODE,U_NAME from OWHS INNER JOIN OUSR on USERID = U_CodTecnico and U_PERFIL = 3 ");
            if (oRecordSet.Fields.Count > 0)
            {
                while (oRecordSet.EoF == false)
                {
                    tecnicos.Add(new SAPTecnicoModel()
                    {
                        WhsCode = oRecordSet.Fields.Item("WhsCode").Value.ToString(),
                        WhsName = oRecordSet.Fields.Item("WhsName").Value.ToString(),
                        USERID = Convert.ToInt32(oRecordSet.Fields.Item("USERID").Value),
                        USER_CODE = oRecordSet.Fields.Item("USER_CODE").Value.ToString(),
                        U_NAME = oRecordSet.Fields.Item("U_NAME").Value.ToString(),
                    });



                    oRecordSet.MoveNext();
                }

            }
            return await Task.FromResult(tecnicos);
        }

        public async Task<List<SAPTecnicoModel>> GetTecnicosTriage(Company company)
        {
            List<SAPTecnicoModel> tecnicos = new();
            SAPbobsCOM.Recordset oRecordSet = (SAPbobsCOM.Recordset)company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            oRecordSet.DoQuery(@$"select USERID, USER_CODE,U_NAME from OUSR Where U_PERFIL = 11 ");
            if (oRecordSet.Fields.Count > 0)
            {
                while (oRecordSet.EoF == false)
                {
                    tecnicos.Add(new SAPTecnicoModel()
                    {
                        USERID = Convert.ToInt32(oRecordSet.Fields.Item("USERID").Value),
                        USER_CODE = oRecordSet.Fields.Item("USER_CODE").Value.ToString(),
                        U_NAME = oRecordSet.Fields.Item("U_NAME").Value.ToString(),
                    });



                    oRecordSet.MoveNext();
                }

            }
            return await Task.FromResult(tecnicos);
        }

        public async Task<SAPTecnicoModel> GetTecnicoWithCode(Company company, string codTecnico)
        {
            SAPTecnicoModel tecnico = new();
            SAPbobsCOM.Recordset oRecordSet = (SAPbobsCOM.Recordset)company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            oRecordSet.DoQuery(@$"select WhsCode, WhsName, USERID, USER_CODE,U_NAME from OWHS INNER JOIN OUSR on USERID = U_CodTecnico Where USERID= '{codTecnico}'");
            if (oRecordSet.Fields.Count > 0)
            {

                tecnico.WhsCode = oRecordSet.Fields.Item("WhsCode").Value.ToString();
                tecnico.WhsName = oRecordSet.Fields.Item("WhsName").Value.ToString();
                tecnico.USERID = Convert.ToInt32(oRecordSet.Fields.Item("USERID").Value);
                tecnico.USER_CODE = oRecordSet.Fields.Item("USER_CODE").Value.ToString();
                tecnico.U_NAME = oRecordSet.Fields.Item("U_NAME").Value.ToString();

            }
            return await Task.FromResult(tecnico);
        }

        public async Task<List<SAPTerminalModelLB>> GetTerminalesLB(Company company)
        {
            List<SAPTerminalModelLB> terminalesLB = new();
            SAPbobsCOM.Recordset oRecordSet = (SAPbobsCOM.Recordset)company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            oRecordSet.DoQuery(@$"SELECT  t.Code, t.Name, t.U_MARCA FROM [@TERMINALES] t INNER JOIN [@MARCAS] m ON t.U_MARCA = m.CODE WHERE t.U_SEGMENTACION = 4 and t.U_GRUPOARTICULO in ('LB', 'LM')");

            if (oRecordSet.Fields.Count > 0)
            {
                while (oRecordSet.EoF == false)
                {
                    terminalesLB.Add(new SAPTerminalModelLB()
                    {
                        Code = oRecordSet.Fields.Item("Code").Value.ToString(),
                        Name = oRecordSet.Fields.Item("Name").Value.ToString(),
                        U_MARCA = oRecordSet.Fields.Item("U_MARCA").Value.ToString()
                    });
                    oRecordSet.MoveNext();
                }

            }
            return await Task.FromResult(terminalesLB);
        }
    }
}
