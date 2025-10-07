<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QUANLYSANPHAM_GUI.aspx.cs" Inherits="QUANLYBANHANG.QUANLYSANPHAM_GUI" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        #form1 {
            height: 542px;
        }
        .auto-style1 {
            height: 182px;
        }
    </style>
</head>
<body style="height: 493px">
    <form id="form1" runat="server">
        <div>
        </div>
        Quản Lý Danh Sách Sản Phẩm<br />
        <br />
        <table style="width: 100%; height: 383px; margin-top: 0px;">
            <tr>
                <td>Mã Danh Mục<asp:DropDownList ID="drpDANHMUC" runat="server">
                    </asp:DropDownList>
                    <br />
                    <br />
                    Mã Sản Phẩm<asp:TextBox ID="txtMASANPHAM" runat="server"></asp:TextBox>
                    <br />
                    <br />
                    Tên Sản Phẩm<asp:TextBox ID="txtTENSANPHAM" runat="server"></asp:TextBox>
                    <br />
                    <br />
                    Đơn Giá&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:TextBox ID="txtDONGIA" runat="server"></asp:TextBox>
                    <br />
                    <br />
                    Số Lượng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:TextBox ID="txtSOLUONG" runat="server"></asp:TextBox>
                    <br />
&nbsp;<br />
                    Upload ẢNh<asp:FileUpload ID="FileANHSANPHAM" runat="server" />
&nbsp;<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Mô Tả<br />
                </td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style1">
                    <asp:TextBox ID="txtMOTA" runat="server" Height="172px" TextMode="MultiLine" Width="1049px"></asp:TextBox>
                </td>
                <td class="auto-style1"></td>
                <td class="auto-style1"></td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="btnInsert" runat="server" Text="Thêm Mới" />
                    <asp:Button ID="btnDelete" runat="server" style="margin-left: 112px" Text="Xóa" Width="92px" />
                    <asp:Button ID="btnUpdate" runat="server" style="margin-left: 146px" Text="Sửa" />
                </td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
        </table>
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" Width="861px">
            <Columns>
                <asp:BoundField DataField="MASANPHAM" HeaderText="Mã sản phẩm" />
                <asp:BoundField DataField="TÉNANPHAM" HeaderText="Tên sản phẩm" />
                <asp:BoundField DataField="DONGIA" HeaderText="Đơn giá" />
                <asp:BoundField DataField="SOLUONG" HeaderText="Số lượng" />
                <asp:BoundField DataField="HINHANH" HeaderText="Ảnh sản phẩm" />
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>
