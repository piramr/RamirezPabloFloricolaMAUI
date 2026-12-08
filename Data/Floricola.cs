using System;
using System.IO;
using System.Collections.Generic;
using Dapper;
using Microsoft.Data.Sqlite;
using RamirezPabloFloricolaMAUI.Clase;

namespace RamirezPabloFloricolaMAUI.Data
{
    public class Floricola
    {
        private SqliteConnection conexion;

        public Floricola(string nombreBdd)
        {
            string ruta = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);

            conexion = new SqliteConnection($"Data Source={ruta}");
            conexion.Open();
            conexion.Execute("PRAGMA foreign_keys = ON;");
        }

        public void CrearTablas()
        {
            string sqlVariedades = @"CREATE TABLE IF NOT EXISTS Variedad (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Nombre TEXT NOT NULL,
                Color TEXT NOT NULL,
                LongitudMinCm INTEGER NOT NULL,
                LongitudMaxCm INTEGER NOT NULL
            );";

            conexion.Execute(sqlVariedades);

            string sqlCajas = @"CREATE TABLE IF NOT EXISTS Caja (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Cliente TEXT NOT NULL,
                TipoCaja TEXT NOT NULL,
                CodigoEtiqueta TEXT NOT NULL UNIQUE,
                Estado TEXT NOT NULL DEFAULT 'Armando',
                FechaCierre TEXT,
                MotivoReapertura TEXT NOT NULL DEFAULT ''
            );";

            conexion.Execute(sqlCajas);

            string sqlBonches = @"CREATE TABLE IF NOT EXISTS Bonche (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                CajaId INTEGER NOT NULL,
                VariedadId INTEGER NOT NULL,
                Bloque TEXT NOT NULL,
                Cosechador TEXT NOT NULL,
                Tallos INTEGER NOT NULL,
                LongitudCm INTEGER NOT NULL,
                Rechazado INTEGER NOT NULL DEFAULT 0,
                CausaRechazo TEXT NOT NULL DEFAULT '',
                FOREIGN KEY (CajaId) REFERENCES Caja(Id),
                FOREIGN KEY (VariedadId) REFERENCES Variedad(Id)
            );";

            conexion.Execute(sqlBonches);
        }

        public Variedad InsertarVariedad(Variedad variedad)
        {
            ValidarVariedad(variedad);

            string sql = @"INSERT INTO Variedad
                (Nombre, Color, LongitudMinCm, LongitudMaxCm)
                VALUES
                (@Nombre, @Color, @LongitudMinCm, @LongitudMaxCm);
                SELECT last_insert_rowid();";

            variedad.Id = conexion.ExecuteScalar<int>(sql, variedad);

            return variedad;
        }

        public List<Variedad> LeerVariedades()
        {
            string sql = "SELECT * FROM Variedad ORDER BY Nombre;";

            return conexion.Query<Variedad>(sql).AsList();
        }

        public Variedad? LeerVariedadPorId(int id)
        {
            string sql = "SELECT * FROM Variedad WHERE Id = @Id;";

            return conexion.QueryFirstOrDefault<Variedad>(
                sql, new { Id = id });
        }

        public bool ActualizarVariedad(Variedad variedad)
        {
            ValidarVariedad(variedad);

            int fueraDeRango = conexion.ExecuteScalar<int>(
                @"SELECT COUNT(*) FROM Bonche
                  WHERE VariedadId = @Id
                  AND (LongitudCm < @Minimo OR LongitudCm > @Maximo);",
                new
                {
                    variedad.Id,
                    Minimo = variedad.LongitudMinCm,
                    Maximo = variedad.LongitudMaxCm
                });

            if (fueraDeRango > 0)
            {
                throw new Exception(
                    "Existen bonches que quedarían fuera del nuevo rango.");
            }

            string sql = @"UPDATE Variedad SET
                Nombre = @Nombre,
                Color = @Color,
                LongitudMinCm = @LongitudMinCm,
                LongitudMaxCm = @LongitudMaxCm
                WHERE Id = @Id;";

            return conexion.Execute(sql, variedad) > 0;
        }

        public bool EliminarVariedad(int id)
        {
            int cantidad = conexion.ExecuteScalar<int>(
                "SELECT COUNT(*) FROM Bonche WHERE VariedadId = @Id;",
                new { Id = id });

            if (cantidad > 0)
            {
                throw new Exception(
                    "No se puede eliminar una variedad que tiene bonches.");
            }

            return conexion.Execute(
                "DELETE FROM Variedad WHERE Id = @Id;",
                new { Id = id }) > 0;
        }

        private void ValidarVariedad(Variedad variedad)
        {
            if (string.IsNullOrWhiteSpace(variedad.Nombre) ||
                string.IsNullOrWhiteSpace(variedad.Color))
            {
                throw new Exception(
                    "Ingrese el nombre y color de la variedad.");
            }

            if (variedad.LongitudMinCm <= 0 ||
                variedad.LongitudMaxCm < variedad.LongitudMinCm)
            {
                throw new Exception(
                    "El rango de longitud de la variedad no es válido.");
            }
        }

        public Caja InsertarCaja(Caja caja)
        {
            ValidarDatosCaja(caja);

            caja.Estado = "Armando";
            caja.FechaCierre = null;
            caja.MotivoReapertura = "";

            string sql = @"INSERT INTO Caja
                (Cliente, TipoCaja, CodigoEtiqueta,
                 Estado, FechaCierre, MotivoReapertura)
                VALUES
                (@Cliente, @TipoCaja, @CodigoEtiqueta,
                 @Estado, @FechaCierre, @MotivoReapertura);
                SELECT last_insert_rowid();";

            caja.Id = conexion.ExecuteScalar<int>(sql, caja);

            return caja;
        }

        public List<Caja> LeerCajas()
        {
            string sql = "SELECT * FROM Caja ORDER BY Id DESC;";

            return conexion.Query<Caja>(sql).AsList();
        }

        public Caja? LeerCajaPorId(int id)
        {
            return conexion.QueryFirstOrDefault<Caja>(
                "SELECT * FROM Caja WHERE Id = @Id;",
                new { Id = id });
        }

        public bool ActualizarCaja(Caja caja)
        {
            ValidarDatosCaja(caja);

            Caja? actual = LeerCajaPorId(caja.Id);

            if (actual == null)
            {
                throw new Exception("Caja no encontrada.");
            }

            if (actual.Estado == "Cerrada")
            {
                throw new Exception(
                    "La caja está cerrada. Primero debe reabrirla.");
            }

            int aceptados = conexion.ExecuteScalar<int>(
                @"SELECT COUNT(*) FROM Bonche
                  WHERE CajaId = @CajaId AND Rechazado = 0;",
                new { CajaId = caja.Id });

            int limite = caja.TipoCaja == "QB" ? 4 : 8;

            if (aceptados > limite)
            {
                throw new Exception(
                    "La caja supera el límite permitido para su tipo.");
            }

            string sql = @"UPDATE Caja SET
                Cliente = @Cliente,
                TipoCaja = @TipoCaja,
                CodigoEtiqueta = @CodigoEtiqueta
                WHERE Id = @Id;";

            return conexion.Execute(sql, caja) > 0;
        }

        public bool EliminarCaja(int id)
        {
            Caja? caja = LeerCajaPorId(id);

            if (caja == null)
            {
                return false;
            }

            if (caja.Estado == "Cerrada")
            {
                throw new Exception(
                    "Primero debe reabrir la caja para eliminarla.");
            }

            int cantidad = conexion.ExecuteScalar<int>(
                "SELECT COUNT(*) FROM Bonche WHERE CajaId = @Id;",
                new { Id = id });

            if (cantidad > 0)
            {
                throw new Exception(
                    "Primero elimine los bonches de esta caja.");
            }

            return conexion.Execute(
                "DELETE FROM Caja WHERE Id = @Id;",
                new { Id = id }) > 0;
        }

        private void ValidarDatosCaja(Caja caja)
        {
            if (string.IsNullOrWhiteSpace(caja.Cliente) ||
                string.IsNullOrWhiteSpace(caja.CodigoEtiqueta))
            {
                throw new Exception(
                    "Ingrese el cliente y el código de etiqueta.");
            }

            if (caja.TipoCaja != "QB" && caja.TipoCaja != "HB")
            {
                throw new Exception(
                    "El tipo de caja debe ser QB o HB.");
            }
        }

        public bool CerrarCaja(int id)
        {
            Caja? caja = LeerCajaPorId(id);

            if (caja == null)
            {
                throw new Exception("Caja no encontrada.");
            }

            if (caja.Estado == "Cerrada")
            {
                throw new Exception("La caja ya está cerrada.");
            }

            int aceptados = conexion.ExecuteScalar<int>(
                @"SELECT COUNT(*) FROM Bonche
                  WHERE CajaId = @Id AND Rechazado = 0;",
                new { Id = id });

            if (aceptados == 0)
            {
                throw new Exception(
                    "No se puede cerrar una caja vacía o con solo bonches rechazados.");
            }

            string sql = @"UPDATE Caja
                SET Estado = 'Cerrada',
                    FechaCierre = @Fecha
                WHERE Id = @Id AND Estado = 'Armando';";

            return conexion.Execute(
                sql,
                new { Id = id, Fecha = DateTime.Now }) > 0;
        }

        public bool ReabrirCaja(int id, string motivo)
        {
            if (string.IsNullOrWhiteSpace(motivo))
            {
                throw new Exception(
                    "Debe indicar un motivo para reabrir la caja.");
            }

            Caja? caja = LeerCajaPorId(id);

            if (caja == null)
            {
                throw new Exception("Caja no encontrada.");
            }

            if (caja.Estado != "Cerrada")
            {
                throw new Exception("La caja no está cerrada.");
            }

            string sql = @"UPDATE Caja
                SET Estado = 'Armando',
                    FechaCierre = NULL,
                    MotivoReapertura = @Motivo
                WHERE Id = @Id AND Estado = 'Cerrada';";

            return conexion.Execute(
                sql,
                new
                {
                    Id = id,
                    Motivo = motivo.Trim()
                }) > 0;
        }

        public Bonche InsertarBonche(Bonche bonche)
        {
            using var transaccion = conexion.BeginTransaction();

            ValidarBonche(bonche, 0, transaccion);

            string sql = @"INSERT INTO Bonche
                (CajaId, VariedadId, Bloque, Cosechador,
                 Tallos, LongitudCm, Rechazado, CausaRechazo)
                VALUES
                (@CajaId, @VariedadId, @Bloque, @Cosechador,
                 @Tallos, @LongitudCm, @Rechazado, @CausaRechazo);
                SELECT last_insert_rowid();";

            bonche.Id = conexion.ExecuteScalar<int>(
                sql, bonche, transaccion);

            transaccion.Commit();

            return bonche;
        }

        public List<Bonche> LeerBonchesPorCaja(int cajaId)
        {
            string sql = @"SELECT * FROM Bonche
                WHERE CajaId = @CajaId ORDER BY Id;";

            return conexion.Query<Bonche>(
                sql, new { CajaId = cajaId }).AsList();
        }

        public Bonche? LeerBonchePorId(int id)
        {
            return conexion.QueryFirstOrDefault<Bonche>(
                "SELECT * FROM Bonche WHERE Id = @Id;",
                new { Id = id });
        }

        public bool ActualizarBonche(Bonche bonche)
        {
            using var transaccion = conexion.BeginTransaction();

            Bonche? anterior = conexion.QueryFirstOrDefault<Bonche>(
                "SELECT * FROM Bonche WHERE Id = @Id;",
                new { bonche.Id },
                transaccion);

            if (anterior == null)
            {
                throw new Exception("Bonche no encontrado.");
            }

            if (anterior.CajaId != bonche.CajaId)
            {
                throw new Exception(
                    "No se permite cambiar un bonche a otra caja.");
            }

            ValidarBonche(bonche, bonche.Id, transaccion);

            string sql = @"UPDATE Bonche SET
                VariedadId = @VariedadId,
                Bloque = @Bloque,
                Cosechador = @Cosechador,
                Tallos = @Tallos,
                LongitudCm = @LongitudCm,
                Rechazado = @Rechazado,
                CausaRechazo = @CausaRechazo
                WHERE Id = @Id;";

            int cantidad = conexion.Execute(
                sql, bonche, transaccion);

            transaccion.Commit();

            return cantidad > 0;
        }

        public bool EliminarBonche(int id)
        {
            Bonche? bonche = LeerBonchePorId(id);

            if (bonche == null)
            {
                return false;
            }

            Caja? caja = LeerCajaPorId(bonche.CajaId);

            if (caja == null || caja.Estado == "Cerrada")
            {
                throw new Exception(
                    "No se pueden eliminar bonches de una caja cerrada.");
            }

            return conexion.Execute(
                "DELETE FROM Bonche WHERE Id = @Id;",
                new { Id = id }) > 0;
        }

        private void ValidarBonche(
            Bonche bonche,
            int idExcluir,
            SqliteTransaction transaccion)
        {
            Caja? caja = conexion.QueryFirstOrDefault<Caja>(
                "SELECT * FROM Caja WHERE Id = @Id;",
                new { Id = bonche.CajaId },
                transaccion);

            if (caja == null)
            {
                throw new Exception("La caja no existe.");
            }

            if (caja.Estado == "Cerrada")
            {
                throw new Exception(
                    "No se puede modificar una caja cerrada.");
            }

            Variedad? variedad = conexion.QueryFirstOrDefault<Variedad>(
                "SELECT * FROM Variedad WHERE Id = @Id;",
                new { Id = bonche.VariedadId },
                transaccion);

            if (variedad == null)
            {
                throw new Exception("Seleccione una variedad válida.");
            }

            if (string.IsNullOrWhiteSpace(bonche.Bloque) ||
                string.IsNullOrWhiteSpace(bonche.Cosechador))
            {
                throw new Exception(
                    "Ingrese el bloque y el cosechador.");
            }

            if (bonche.LongitudCm < variedad.LongitudMinCm ||
                bonche.LongitudCm > variedad.LongitudMaxCm)
            {
                throw new Exception(
                    "La longitud debe estar entre " +
                    variedad.LongitudMinCm + " y " +
                    variedad.LongitudMaxCm + " cm.");
            }

            if (bonche.LongitudCm >= 80)
            {
                bonche.Tallos = 20;
            }
            else
            {
                bonche.Tallos = 25;
            }

            if (bonche.Rechazado)
            {
                if (string.IsNullOrWhiteSpace(bonche.CausaRechazo))
                {
                    throw new Exception(
                        "Debe indicar la causa del rechazo.");
                }
            }
            else
            {
                bonche.CausaRechazo = "";
            }

            if (!bonche.Rechazado)
            {
                int cantidad = conexion.ExecuteScalar<int>(
                    @"SELECT COUNT(*) FROM Bonche
                      WHERE CajaId = @CajaId
                      AND Rechazado = 0
                      AND Id != @IdExcluir;",
                    new
                    {
                        bonche.CajaId,
                        IdExcluir = idExcluir
                    },
                    transaccion);

                int limite = caja.TipoCaja == "QB" ? 4 : 8;

                if (cantidad >= limite)
                {
                    throw new Exception(
                        "La caja " + caja.TipoCaja +
                        " admite máximo " + limite +
                        " bonches aceptados.");
                }
            }
        }

        public ResumenCaja ObtenerResumenCaja(int cajaId)
        {
            string sql = @"SELECT
                COUNT(*) AS TotalBonches,
                COALESCE(SUM(CASE WHEN Rechazado = 0
                    THEN 1 ELSE 0 END), 0) AS BonchesAceptados,
                COALESCE(SUM(CASE WHEN Rechazado = 1
                    THEN 1 ELSE 0 END), 0) AS BonchesRechazados,
                COALESCE(SUM(CASE WHEN Rechazado = 0
                    THEN Tallos ELSE 0 END), 0) AS TotalTallos,
                COUNT(DISTINCT CASE WHEN Rechazado = 0
                    THEN VariedadId END) AS VariedadesDistintas
                FROM Bonche
                WHERE CajaId = @CajaId;";

            return conexion.QuerySingle<ResumenCaja>(
                sql, new { CajaId = cajaId });
        }

        public List<ReporteRechazo> LeerReporteRechazos()
        {
            string sql = @"SELECT
                b.Id,
                b.CajaId,
                c.CodigoEtiqueta,
                c.Cliente,
                v.Nombre AS VariedadNombre,
                b.Bloque,
                b.Cosechador,
                b.LongitudCm,
                b.Tallos,
                b.CausaRechazo
                FROM Bonche b
                INNER JOIN Caja c ON b.CajaId = c.Id
                INNER JOIN Variedad v ON b.VariedadId = v.Id
                WHERE b.Rechazado = 1
                ORDER BY b.Id DESC;";

            return conexion.Query<ReporteRechazo>(sql).AsList();
        }
    }

    public class ResumenCaja
    {
        public int TotalBonches { get; set; }
        public int BonchesAceptados { get; set; }
        public int BonchesRechazados { get; set; }
        public int TotalTallos { get; set; }
        public int VariedadesDistintas { get; set; }
    }

    public class ReporteRechazo
    {
        public int Id { get; set; }
        public int CajaId { get; set; }
        public string CodigoEtiqueta { get; set; } = "";
        public string Cliente { get; set; } = "";
        public string VariedadNombre { get; set; } = "";
        public string Bloque { get; set; } = "";
        public string Cosechador { get; set; } = "";
        public int LongitudCm { get; set; }
        public int Tallos { get; set; }
        public string CausaRechazo { get; set; } = "";
    }
}
