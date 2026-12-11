using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;

namespace PatternFit
{
    public class MaHangItem
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string CreatedDate { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string DisplayText => $"{Code}  (Ngày: {CreatedDate})";
    }

    public class ThongSoItem
    {
        public int Id { get; set; }
        public int MaHangId { get; set; }
        public string TenThongSo { get; set; } = string.Empty;
        public double TsBanDau { get; set; }
        public double TsTrenRap { get; set; }
        public double DoThucTe { get; set; }
        public double DoCo { get; set; }
        public double DoTieuHao { get; set; }

        public double LechRapBanDau => TsTrenRap - TsBanDau;
        public double LechRapThucTe => DoThucTe - TsTrenRap;
        public double Target => TsBanDau - LechRapThucTe + LechRapBanDau - (TsBanDau * (DoCo / 100.0)) + DoTieuHao;
        public double CanDieuChinh => Target - TsBanDau;
    }

    public static class DatabaseHelper
    {
        public static string AppDirectory => AppContext.BaseDirectory;
        public static string DbPath => Path.Combine(AppDirectory, "pattern_fit.db");
        private static string ConnectionString => $"Data Source={DbPath}";

        public static void InitializeDatabase()
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            using (var pragmaCmd = conn.CreateCommand())
            {
                pragmaCmd.CommandText = "PRAGMA foreign_keys = ON;";
                pragmaCmd.ExecuteNonQuery();
            }

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS ma_hang (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    code TEXT NOT NULL UNIQUE,
                    created_date TEXT NOT NULL,
                    is_active INTEGER NOT NULL DEFAULT 1
                );

                CREATE TABLE IF NOT EXISTS thong_so (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ma_hang_id INTEGER NOT NULL,
                    ten_thong_so TEXT NOT NULL,
                    ts_ban_dau REAL NOT NULL,
                    ts_tren_rap REAL NOT NULL,
                    do_thuc_te REAL NOT NULL,
                    do_co REAL NOT NULL,
                    do_tieu_hao REAL NOT NULL,
                    FOREIGN KEY (ma_hang_id) REFERENCES ma_hang(id) ON DELETE CASCADE
                );
            ";
            cmd.ExecuteNonQuery();
        }

        public static List<MaHangItem> GetMaHangList(string keyword = "", bool onlyActive = false)
        {
            var list = new List<MaHangItem>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            string sql = "SELECT id, code, created_date, is_active FROM ma_hang WHERE 1=1";
            if (onlyActive)
            {
                sql += " AND is_active = 1";
            }
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                sql += " AND code LIKE @kw";
                cmd.Parameters.AddWithValue("@kw", $"%{keyword.Trim()}%");
            }
            sql += " ORDER BY created_date DESC, id DESC;";
            cmd.CommandText = sql;

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new MaHangItem
                {
                    Id = reader.GetInt32(0),
                    Code = reader.GetString(1),
                    CreatedDate = reader.GetString(2),
                    IsActive = reader.GetInt32(3) == 1
                });
            }
            return list;
        }

        public static void AddMaHang(string code, string createdDate, bool isActive)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO ma_hang (code, created_date, is_active) VALUES (@code, @date, @active);";
            cmd.Parameters.AddWithValue("@code", code.Trim());
            cmd.Parameters.AddWithValue("@date", createdDate.Trim());
            cmd.Parameters.AddWithValue("@active", isActive ? 1 : 0);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateMaHang(int id, string code, string createdDate, bool isActive)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE ma_hang SET code = @code, created_date = @date, is_active = @active WHERE id = @id;";
            cmd.Parameters.AddWithValue("@code", code.Trim());
            cmd.Parameters.AddWithValue("@date", createdDate.Trim());
            cmd.Parameters.AddWithValue("@active", isActive ? 1 : 0);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteMaHang(int id)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using (var pragmaCmd = conn.CreateCommand())
            {
                pragmaCmd.CommandText = "PRAGMA foreign_keys = ON;";
                pragmaCmd.ExecuteNonQuery();
            }
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM ma_hang WHERE id = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public static List<ThongSoItem> GetThongSoByMaHang(int maHangId)
        {
            var list = new List<ThongSoItem>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT id, ma_hang_id, ten_thong_so, ts_ban_dau, ts_tren_rap, do_thuc_te, do_co, do_tieu_hao
                FROM thong_so
                WHERE ma_hang_id = @mhid
                ORDER BY id ASC;";
            cmd.Parameters.AddWithValue("@mhid", maHangId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ThongSoItem
                {
                    Id = reader.GetInt32(0),
                    MaHangId = reader.GetInt32(1),
                    TenThongSo = reader.GetString(2),
                    TsBanDau = reader.GetDouble(3),
                    TsTrenRap = reader.GetDouble(4),
                    DoThucTe = reader.GetDouble(5),
                    DoCo = reader.GetDouble(6),
                    DoTieuHao = reader.GetDouble(7)
                });
            }
            return list;
        }

        public static void AddThongSo(ThongSoItem item)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO thong_so (ma_hang_id, ten_thong_so, ts_ban_dau, ts_tren_rap, do_thuc_te, do_co, do_tieu_hao)
                VALUES (@mhid, @ten, @bd, @rap, @tt, @co, @th);";
            cmd.Parameters.AddWithValue("@mhid", item.MaHangId);
            cmd.Parameters.AddWithValue("@ten", item.TenThongSo.Trim());
            cmd.Parameters.AddWithValue("@bd", item.TsBanDau);
            cmd.Parameters.AddWithValue("@rap", item.TsTrenRap);
            cmd.Parameters.AddWithValue("@tt", item.DoThucTe);
            cmd.Parameters.AddWithValue("@co", item.DoCo);
            cmd.Parameters.AddWithValue("@th", item.DoTieuHao);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateThongSo(ThongSoItem item)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                UPDATE thong_so
                SET ten_thong_so = @ten,
                    ts_ban_dau = @bd,
                    ts_tren_rap = @rap,
                    do_thuc_te = @tt,
                    do_co = @co,
                    do_tieu_hao = @th
                WHERE id = @id;";
            cmd.Parameters.AddWithValue("@ten", item.TenThongSo.Trim());
            cmd.Parameters.AddWithValue("@bd", item.TsBanDau);
            cmd.Parameters.AddWithValue("@rap", item.TsTrenRap);
            cmd.Parameters.AddWithValue("@tt", item.DoThucTe);
            cmd.Parameters.AddWithValue("@co", item.DoCo);
            cmd.Parameters.AddWithValue("@th", item.DoTieuHao);
            cmd.Parameters.AddWithValue("@id", item.Id);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteThongSo(int id)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM thong_so WHERE id = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
