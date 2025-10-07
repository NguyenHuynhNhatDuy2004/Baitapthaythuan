using QUANLYBANHANG;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QUANLYBANHANG.ADMIN.BUSINESSLOGIC
{
	public class QUANLYSANPHAM_BUSINESSLOGIC
	{
		ADONET ado; // Thay thế lớp xử lý dữ liệu cũ
		Page pageSANPHAM;

		public QUANLYSANPHAM_BUSINESSLOGIC(Page page)
		{
			pageSANPHAM = page;
			ado = new ADONET();
		}

		// Lấy dữ liệu đổ vào dropdown danh mục
		public void SetValueDropdownlistDanhMuc()
		{
			DataTable tb = ado.BANGProcedurce("psGetTableDANHMUC", null);
			DropDownList drp = (DropDownList)pageSANPHAM.FindControl("drpDANHMUC");
			drp.DataSource = tb;
			drp.DataTextField = "TENDANHMUC";
			drp.DataValueField = "MADANHMUC";
			drp.DataBind();
		}

		// Lấy dữ liệu đổ vào GridView sản phẩm
		public void SetValueGridViewSanPham()
		{
			DataTable tb = ado.BANGProcedurce("psGetTableSANPHAM", null);
			GridView grv = (GridView)pageSANPHAM.FindControl("grvSANPHAM");
			grv.DataSource = tb;
			grv.DataBind();
		}

		// Upload ảnh sản phẩm
		public string UploadAnh()
		{
			FileUpload fileupload = (FileUpload)pageSANPHAM.FindControl("FileANHSANPHAM");
			string fileName = null;

			if (fileupload.HasFile)
			{
				fileName = fileupload.FileName;
				string path = pageSANPHAM.Server.MapPath("\\IMAGES\\");
				fileupload.PostedFile.SaveAs(path + fileName);
			}
			return fileName;
		}

		// Thêm mới sản phẩm
		public int InsertRecordSanPham()
		{
			string file = UploadAnh();
			object madanhmuc = ((DropDownList)pageSANPHAM.FindControl("drpDANHMUC")).SelectedValue;
			object tensanpham = ((TextBox)pageSANPHAM.FindControl("txtTENSANPHAM")).Text;
			object mota = ((TextBox)pageSANPHAM.FindControl("txtMOTA")).Text;
			object soluong = ((TextBox)pageSANPHAM.FindControl("txtSOLUONG")).Text;
			object dongia = ((TextBox)pageSANPHAM.FindControl("txtDONGIA")).Text;

			SqlParameter[] pr = new SqlParameter[]
			{
				new SqlParameter("@TENSANPHAM", tensanpham),
				new SqlParameter("@DONGIA", dongia),
				new SqlParameter("@SOLUONG", soluong),
				new SqlParameter("@HINHANH", file ?? (object)DBNull.Value),
				new SqlParameter("@MOTA", mota),
				new SqlParameter("@MADANHMUC", madanhmuc)
			};

			int k = ado.ExeCuteProcedurce("psInsertRecordSANPHAM", pr);
			return k;
		}

		// Sửa sản phẩm
		public int UpdateRecordSanPham(string masanpham)
		{
			string file = UploadAnh();
			object madanhmuc = ((DropDownList)pageSANPHAM.FindControl("drpDANHMUC")).SelectedValue;
			object tensanpham = ((TextBox)pageSANPHAM.FindControl("txtTENSANPHAM")).Text;
			object mota = ((TextBox)pageSANPHAM.FindControl("txtMOTA")).Text;
			object soluong = ((TextBox)pageSANPHAM.FindControl("txtSOLUONG")).Text;
			object dongia = ((TextBox)pageSANPHAM.FindControl("txtDONGIA")).Text;

			SqlParameter[] pr = new SqlParameter[]
			{
				new SqlParameter("@MASANPHAM", masanpham),
				new SqlParameter("@TENSANPHAM", tensanpham),
				new SqlParameter("@DONGIA", dongia),
				new SqlParameter("@SOLUONG", soluong),
				new SqlParameter("@HINHANH", file ?? (object)DBNull.Value),
				new SqlParameter("@MOTA", mota),
				new SqlParameter("@MADANHMUC", madanhmuc)
			};

			int k = ado.ExeCuteProcedurce("psUpdateRecordSANPHAM", pr);
			return k;
		}

		// Xóa sản phẩm
		public int DeleteRecordSanPham(string masanpham)
		{
			SqlParameter[] pr = new SqlParameter[]
			{
				new SqlParameter("@MASANPHAM", masanpham)
			};

			int k = ado.ExeCuteProcedurce("psDeleteRecordSANPHAM", pr);
			return k;
		}
	}
}
