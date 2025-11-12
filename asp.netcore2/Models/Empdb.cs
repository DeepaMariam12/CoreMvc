using System.Data;
using System.Data.SqlClient;



namespace asp.netcore2.Models
{
    public class Empdb
    {
        SqlConnection con = new SqlConnection(@"server=LAPTOP-8ROCTNES\SQLEXPRESS;database=Aspmvccore;integrated security=true;");
        public string insertdb(Empcls emp)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_insert", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@empname", emp.empname);
                cmd.Parameters.AddWithValue("@empaddr", emp.empaddr);
                cmd.Parameters.AddWithValue("@salary", emp.salary);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return ("Insert successfull");
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return "error:" + ex.Message;
            }

        }
        public int Login(Empcls emp)
        {
            try
            {
                int cid = 0;
                SqlCommand cmd = new SqlCommand("sp_login", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@eid", emp.empid);
                cmd.Parameters.AddWithValue("@empname", emp.empname);
                con.Open();
                 cid = Convert.ToInt32(cmd.ExecuteScalar().ToString());
                con.Close();
                return cid;
            }
            catch (Exception )
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                throw;
            }

        }
        public Empcls profileview(int empid)
        {
            var getdata = new Empcls();
            try { 
            SqlCommand cmd = new SqlCommand("sp_fullpro", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@eid", empid);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    getdata = new Empcls
                        {
                        empid = Convert.ToInt32(dr["Emp_id"]),
                        empname = dr["Emp_name"].ToString(),
                        empaddr = dr["Emp_address"].ToString(),
                        salary = dr["salary"].ToString()
                    };

                }
                con.Close();
                return getdata;
            }
            catch(Exception )
            {
                if(con.State==ConnectionState.Open)
                {
                    con.Close();
                }
                throw;
            }
        }
        public string updatedb(Empcls emp)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_update", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@eid", emp.empid);
                cmd.Parameters.AddWithValue("@addr", emp.empaddr);
                cmd.Parameters.AddWithValue("@salary", emp.salary);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return ("Updated");
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return "error:" + ex.Message;
            }

        }
        public List<Empcls> selectdb()
        {
            var list = new List<Empcls>();
            try
            {
                SqlCommand cmd = new SqlCommand("sp_selectall", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while(dr.Read())
                {
                    var obj = new Empcls
                    {
                        empid = Convert.ToInt32(dr["Emp_id"].ToString()),
                        empname = dr["Emp_name"].ToString(),
                        empaddr = dr["Emp_address"].ToString(),
                        salary = dr["salary"].ToString()
                    };
                    list.Add(obj);
                }
                con.Close();
                return list;
            }
            catch(Exception )
            {
                if(con.State==ConnectionState.Open)
                {
                    con.Close();
                }
                throw;
            }
          
        }
    }
}
