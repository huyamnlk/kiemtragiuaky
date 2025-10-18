using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using DAL.MODEL;

public class SanphamBLL
{
    private Model1 db = new Model1();

    // Lấy danh sách sản phẩm
    public List<Sanpham> GetAll()
    {
        return db.Sanphams.Include("LoaiSP").ToList();
    }

    // Lấy danh sách loại sản phẩm
    public List<LoaiSP> GetLoaiSP()
    {
        return db.LoaiSPs.ToList();
    }

    // Thêm sản phẩm
    public void Add(Sanpham sp)
    {
        db.Sanphams.Add(sp);
        db.SaveChanges();
    }

    // Sửa sản phẩm
    public void Update(Sanpham sp)
    {
        var existing = db.Sanphams.Find(sp.MaSP);
        if (existing != null)
        {
            existing.TenSP = sp.TenSP;
            existing.Ngaynhap = sp.Ngaynhap;
            existing.MaLoai = sp.MaLoai;
            db.SaveChanges();
        }
    }

    // Xóa sản phẩm
    public void Delete(string maSP)
    {
        var sp = db.Sanphams.Find(maSP);
        if (sp != null)
        {
            db.Sanphams.Remove(sp);
            db.SaveChanges();
        }
    }

    // Tìm kiếm theo tên
    public List<Sanpham> SearchByName(string ten)
    {
        return db.Sanphams
            .Include("LoaiSP")
            .Where(x => x.TenSP.Contains(ten))
            .ToList();
    }
}
