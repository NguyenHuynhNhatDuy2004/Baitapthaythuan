using QUANLYBANHANG.ADMIN.BUSINESSLOGIC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using QUANLYBANHANG.ADMIN.BUSINESSLOGIC;

namespace QUANLYBANHANG.ADMIN.GUI
{
	public class QUANLYSANPHAM_GUI : System.Web.UI.Page
	{
		QUANLYSANPHAM_BUSINESSLOGIC businesslogic;

		protected void Page_Load(object sender, EventArgs e)
		{
			// Khởi tạo tầng nghiệp vụ
			businesslogic = new QUANLYSANPHAM_BUSINESSLOGIC(this);

			if (!IsPostBack) // tránh load lại danh mục & grid mỗi khi postback
			{
				businesslogic.SetValueDropdownlistDanhMuc();
				businesslogic.SetValueGridViewSanPham();
			}
		}

		protected void btnInsert_Click(object sender, EventArgs e)
		{
			try
			{
				int k = businesslogic.InsertRecordSanPham();
				if (k > 0)
				{
					// Thông báo thêm thành công
					ScriptManager.RegisterStartupScript(this, GetType(), "msg",
						"alert('Thêm sản phẩm thành công!');", true);
					businesslogic.SetValueGridViewSanPham();
				}
				else
				{
					ScriptManager.RegisterStartupScript(this, GetType(), "msg",
						"alert('Không thể thêm sản phẩm!');", true);
				}
			}
			catch (Exception ex)
			{
				ScriptManager.RegisterStartupScript(this, GetType(), "msg",
					"alert('Lỗi: " + ex.Message + "');", true);
			}
		}
	}
}