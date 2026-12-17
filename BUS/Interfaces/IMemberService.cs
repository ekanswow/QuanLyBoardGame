using DAL.Entities;

namespace BUS.Interfaces
{
    public interface IMemberService
    {
        List<Member> GetAll();
        Member? GetById(string maTheThanhVien);
        List<Member> Search(string? keyword, string? hangThe = null);
        void Add(Member member);
        void Update(Member member);
        void Delete(string maTheThanhVien);
    }
}