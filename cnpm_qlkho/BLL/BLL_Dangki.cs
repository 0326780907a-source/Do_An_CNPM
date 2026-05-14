using cnpm_qlkho.DAL;

namespace cnpm_qlkho.BLL
{
    public class BLL_Dangki
    {
        DAL_Dangki dal = new DAL_Dangki();

        public string DangKy(string user, string pass, string email)
        {
            if (string.IsNullOrWhiteSpace(user) ||
                string.IsNullOrWhiteSpace(pass) ||
                string.IsNullOrWhiteSpace(email))
                return "empty";

            return dal.DangKy(user, pass, email);
        }
    }
}