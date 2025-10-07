using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace QUANLYBANHANG.ADMIN.PROCESSDATA
{
	public class QUANLYSANPHAM_PROCESSDATA
	{
		QUANLYBANHANG.ADONET xulydulieu;

		public QUANLYSANPHAM_PROCESSDATA()
		{
			xulydulieu = new QUANLYBANHANG.ADONET();
		}

		// ✅ Lấy danh mục sản phẩm
		public DataTable getTableDanhmuc()
		{
			SqlParameter[] pr = new SqlParameter[1];
			pr[0] = new SqlParameter("@MADANHMUC", DBNull.Value);
			return xulydulieu.BANGProcedurce("psGetTableDANHMUC", pr);
		}

		// ✅ Lấy danh sách sản phẩm
		public DataTable getTableSanPham()
		{
			SqlParameter[] pr = new SqlParameter[1];
			pr[0] = new SqlParameter("@MASANPHAM", DBNull.Value);
			return xulydulieu.BANGProcedurce("psGetTableSANPHAM", pr);
		}

		// ✅ Thêm sản phẩm mới
		public int InsertRecord(Dictionary<string, object> list)
		{
			SqlParameter[] pr = new SqlParameter[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				var item = list.ElementAt(i);
				pr[i] = new SqlParameter(item.Key, item.Value ?? DBNull.Value);
			}

			return xulydulieu.ExeCuteProcedurce("psInsertRecordSANPHAM", pr);
		}

		// ✅ Cập nhật sản phẩm
		public int UpdateRecord(Dictionary<string, object> list)
		{
			SqlParameter[] pr = new SqlParameter[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				var item = list.ElementAt(i);
				pr[i] = new SqlParameter(item.Key, item.Value ?? DBNull.Value);
			}

			return xulydulieu.ExeCuteProcedurce("psUpdateRecordSANPHAM", pr);
		}

		// ✅ Xóa sản phẩm
		public int DeleteRecord(Dictionary<string, object> list)
		{
			SqlParameter[] pr = new SqlParameter[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				var item = list.ElementAt(i);
				pr[i] = new SqlParameter(item.Key, item.Value ?? DBNull.Value);
			}

			return xulydulieu.ExeCuteProcedurce("psDeleteRecordSANPHAM", pr);
		}
	}
}